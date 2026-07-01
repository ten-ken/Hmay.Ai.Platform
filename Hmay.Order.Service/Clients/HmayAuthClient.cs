using System.Net.Http.Headers;
using System.Text.Json;
using Hmay.Common.Const.Constants;
using Hmay.Common.Dto.Dtos;
using Hmay.Common.Exception.Exceptions;
using Microsoft.Extensions.Configuration;
using Polly;
using Polly.CircuitBreaker;
using Polly.Extensions.Http;
using Polly.Timeout;

namespace Hmay.Order.Service.Clients;

/// <summary>
/// 认证服务客户端 - 通过 Nacos 发现服务地址，使用 Polly 进行容错保护
/// </summary>
public interface IHmayAuthClient
{
    Task<UserInfoDto?> GetUserInfoAsync(long userId, string? token = null);
    Task<bool> ValidateTokenAsync(string token);
}

public class HmayAuthClient : IHmayAuthClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<HmayAuthClient> _logger;
    private readonly IConfiguration _configuration;

    public HmayAuthClient(
        HttpClient httpClient,
        ILogger<HmayAuthClient> logger,
        IConfiguration configuration)
    {
        _httpClient = httpClient;
        _logger = logger;
        _configuration = configuration;

        // 配置基础地址 - 实际部署时通过 Nacos 动态发现
        var baseUrl = _configuration["ServiceEndpoints:AuthService"] ?? "http://localhost:5001";
        _httpClient.BaseAddress = new Uri(baseUrl);
        _httpClient.Timeout = TimeSpan.FromSeconds(10);
    }

    public async Task<UserInfoDto?> GetUserInfoAsync(long userId, string? token = null)
    {
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();
        var success = false;

        try
        {
            var request = new HttpRequestMessage(HttpMethod.Get, $"/api/users/{userId}");
            if (!string.IsNullOrEmpty(token))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token.Replace("Bearer ", ""));
            }

            // 传递 trace header
            if (System.Diagnostics.Activity.Current?.Id != null)
            {
                request.Headers.Add("traceparent", System.Diagnostics.Activity.Current.Id);
            }

            var response = await _httpClient.SendAsync(request);
            success = response.IsSuccessStatusCode;

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("调用 Auth 服务获取用户信息失败 UserId={UserId} StatusCode={StatusCode}",
                    userId, response.StatusCode);
                return null;
            }

            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<ApiResult<UserInfoDto>>(content, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return result?.Data;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "调用 Auth 服务获取用户信息异常 UserId={UserId}", userId);
            throw new ServiceInvocationException(SystemConstants.Services.AuthService, ex.Message);
        }
        finally
        {
            stopwatch.Stop();
            _logger.LogInformation("AuthClient.GetUserInfoAsync UserId={UserId} 耗时 {ElapsedMs}ms 成功={Success}",
                userId, stopwatch.ElapsedMilliseconds, success);
        }
    }

    public async Task<bool> ValidateTokenAsync(string token)
    {
        try
        {
            var request = new HttpRequestMessage(HttpMethod.Get, "/api/auth/userinfo");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token.Replace("Bearer ", ""));

            var response = await _httpClient.SendAsync(request);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "调用 Auth 服务验证 Token 异常");
            return false;
        }
    }
}

/// <summary>
/// Polly 策略工厂 - 为 HttpClient 配置重试、熔断、超时策略
/// </summary>
public static class PollyPolicyFactory
{
    /// <summary>
    /// 创建组合策略：重试 + 熔断 + 超时
    /// </summary>
    public static IAsyncPolicy<HttpResponseMessage> CreateCombinedPolicy(IConfiguration configuration, ILogger logger)
    {
        var retryCount = int.Parse(configuration["Polly:RetryCount"] ?? "3");
        var cbThreshold = int.Parse(configuration["Polly:CircuitBreakerThreshold"] ?? "5");
        var cbDuration = TimeSpan.FromSeconds(int.Parse(configuration["Polly:CircuitBreakerDurationSeconds"] ?? "30"));
        var timeout = TimeSpan.FromSeconds(int.Parse(configuration["Polly:TimeoutSeconds"] ?? "10"));

        // 重试策略 - 仅对瞬时故障重试
        var retryPolicy = HttpPolicyExtensions
            .HandleTransientHttpError()
            .Or<TimeoutRejectedException>()
            .WaitAndRetryAsync(
                retryCount,
                retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)),
                onRetry: (outcome, delay, retryCount, context) =>
                {
                    logger.LogWarning("Polly 重试 第 {RetryCount} 次, 延迟 {Delay}s, 原因: {Reason}",
                        retryCount, delay.TotalSeconds, outcome.Exception?.Message ?? outcome.Result?.StatusCode.ToString());
                });

        // 熔断策略 - 连续失败达到阈值后熔断
        var circuitBreakerPolicy = HttpPolicyExtensions
            .HandleTransientHttpError()
            .CircuitBreakerAsync(
                handledEventsAllowedBeforeBreaking: cbThreshold,
                durationOfBreak: cbDuration,
                onBreak: (result, duration) =>
                {
                    logger.LogWarning("Polly 熔断器打开, 持续 {Duration}s", duration.TotalSeconds);
                },
                onReset: () =>
                {
                    logger.LogInformation("Polly 熔断器恢复");
                });

        // 超时策略
        var timeoutPolicy = Policy.TimeoutAsync<HttpResponseMessage>(timeout, TimeoutStrategy.Pessimistic,
            onTimeoutAsync: (context, span, task) =>
            {
                logger.LogWarning("Polly 超时 {Timeout}s", span.TotalSeconds);
                return Task.CompletedTask;
            });

        // 组合：熔断 -> 重试 -> 超时
        return Policy.WrapAsync(circuitBreakerPolicy, retryPolicy, timeoutPolicy);
    }
}
