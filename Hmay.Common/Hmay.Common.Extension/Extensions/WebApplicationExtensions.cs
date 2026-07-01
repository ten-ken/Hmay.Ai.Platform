using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Hmay.Common.Dto.Dtos;
using Hmay.Common.Exception.Exceptions;
using Microsoft.AspNetCore.Builder;

namespace Hmay.Common.Extension.Extensions;

/// <summary>
/// Web 应用扩展方法
/// </summary>
public static class WebApplicationExtensions
{
    /// <summary>
    /// 使用统一异常处理中间件
    /// </summary>
    public static IApplicationBuilder UseGlobalExceptionHandler(this IApplicationBuilder app)
    {
        return app.UseMiddleware<GlobalExceptionMiddleware>();
    }

    /// <summary>
    /// 使用请求追踪中间件
    /// </summary>
    public static IApplicationBuilder UseRequestTracing(this IApplicationBuilder app)
    {
        return app.UseMiddleware<RequestTracingMiddleware>();
    }
}

/// <summary>
/// 全局异常处理中间件
/// </summary>
public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (BusinessException ex)
        {
            _logger.LogWarning(ex, "业务异常: {Message}, ErrorCode: {ErrorCode}", ex.Message, ex.ErrorCode);
            await WriteResponseAsync(context, ex.ErrorCode, ex.Message);
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning(ex, "未授权异常: {Message}", ex.Message);
            await WriteResponseAsync(context, 401, "未授权访问");
        }
        catch (System.Exception ex)
        {
            _logger.LogError(ex, "系统异常: {Message}", ex.Message);
            await WriteResponseAsync(context, 500, "系统内部错误，请稍后重试");
        }
    }

    private static async Task WriteResponseAsync(HttpContext context, int code, string message)
    {
        context.Response.ContentType = "application/json; charset=utf-8";
        context.Response.StatusCode = code >= 400 && code < 600 ? code : 500;

        var result = ApiResult.Fail(message, code);
        var json = JsonSerializer.Serialize(result, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });
        await context.Response.WriteAsync(json);
    }
}

/// <summary>
/// 请求追踪中间件 - 注入 TraceId
/// </summary>
public class RequestTracingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestTracingMiddleware> _logger;

    public RequestTracingMiddleware(RequestDelegate next, ILogger<RequestTracingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var traceId = context.Request.Headers["X-Trace-Id"].FirstOrDefault()
                      ?? Guid.NewGuid().ToString("N");

        context.Response.Headers["X-Trace-Id"] = traceId;
        context.Items["TraceId"] = traceId;

        var stopwatch = System.Diagnostics.Stopwatch.StartNew();
        try
        {
            await _next(context);
        }
        finally
        {
            stopwatch.Stop();
            _logger.LogInformation(
                "请求 {Method} {Path} 状态码 {StatusCode} 耗时 {ElapsedMs}ms TraceId {TraceId}",
                context.Request.Method,
                context.Request.Path,
                context.Response.StatusCode,
                stopwatch.ElapsedMilliseconds,
                traceId);
        }
    }
}

/// <summary>
/// 集合扩展方法
/// </summary>
public static class CollectionExtensions
{
    public static bool IsNullOrEmpty<T>(this IEnumerable<T>? source)
    {
        return source == null || !source.Any();
    }

    public static List<T> ToSafeList<T>(this IEnumerable<T>? source)
    {
        return source?.ToList() ?? new List<T>();
    }
}

/// <summary>
/// 字符串扩展方法
/// </summary>
public static class StringExtensions
{
    public static bool IsNullOrWhiteSpace(this string? value)
    {
        return string.IsNullOrWhiteSpace(value);
    }

    public static bool HasValue(this string? value)
    {
        return !string.IsNullOrWhiteSpace(value);
    }

    public static string TrimSafe(this string? value)
    {
        return value?.Trim() ?? string.Empty;
    }
}
