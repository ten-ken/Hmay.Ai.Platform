using Microsoft.Extensions.Logging;
using System.Security.Cryptography;
using System.Text;

namespace Hmay.Common.Helper.Helpers;

/// <summary>
/// 密码加密工具 - 使用 BCrypt 进行密码哈希
/// </summary>
public static class PasswordHelper
{
    /// <summary>
    /// 对密码进行哈希处理
    /// </summary>
    public static string HashPassword(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
            throw new ArgumentException("密码不能为空", nameof(password));
        return BCrypt.Net.BCrypt.HashPassword(password, workFactor: 12);
    }

    /// <summary>
    /// 验证密码
    /// </summary>
    public static bool VerifyPassword(string password, string hash)
    {
        if (string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(hash))
            return false;
        try
        {
            return BCrypt.Net.BCrypt.Verify(password, hash);
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// 生成随机密码
    /// </summary>
    public static string GenerateRandomPassword(int length = 12)
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789!@#$%^&*";
        var result = new StringBuilder(length);
        using var rng = RandomNumberGenerator.Create();
        var buffer = new byte[sizeof(uint)];

        for (int i = 0; i < length; i++)
        {
            rng.GetBytes(buffer);
            uint num = BitConverter.ToUInt32(buffer, 0);
            result.Append(chars[(int)(num % (uint)chars.Length)]);
        }
        return result.ToString();
    }
}

/// <summary>
/// 字符串工具类
/// </summary>
public static class StringHelper
{
    /// <summary>
    /// 生成订单号 - 格式: yyyyMMddHHmmss + 6位随机数
    /// </summary>
    public static string GenerateOrderNo()
    {
        var timestamp = DateTime.UtcNow.ToString("yyyyMMddHHmmss");
        var random = RandomNumberGenerator.GetInt32(100000, 999999);
        return $"ORD{timestamp}{random}";
    }

    /// <summary>
    /// 生成会话ID
    /// </summary>
    public static string GenerateConversationId()
    {
        return Guid.NewGuid().ToString("N");
    }

    /// <summary>
    /// 生成 TraceId
    /// </summary>
    public static string GenerateTraceId()
    {
        return Guid.NewGuid().ToString("N");
    }

    /// <summary>
    /// 安全截断字符串
    /// </summary>
    public static string SafeSubstring(string? input, int maxLength)
    {
        if (string.IsNullOrEmpty(input)) return string.Empty;
        return input.Length <= maxLength ? input : input[..maxLength];
    }

    /// <summary>
    /// 转换为驼峰命名
    /// </summary>
    public static string ToCamelCase(string str)
    {
        if (string.IsNullOrEmpty(str)) return str;
        return char.ToLowerInvariant(str[0]) + str[1..];
    }
}

/// <summary>
/// 时间工具类
/// </summary>
public static class DateTimeHelper
{
    /// <summary>
    /// 获取当前时间戳（秒）
    /// </summary>
    public static long GetTimestamp()
    {
        return DateTimeOffset.UtcNow.ToUnixTimeSeconds();
    }

    /// <summary>
    /// 获取当前时间戳（毫秒）
    /// </summary>
    public static long GetTimestampMillis()
    {
        return DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
    }

    /// <summary>
    /// 时间戳转 DateTime
    /// </summary>
    public static DateTime FromTimestamp(long timestamp)
    {
        return DateTimeOffset.FromUnixTimeSeconds(timestamp).UtcDateTime;
    }

    /// <summary>
    /// 格式化为 ISO 8601
    /// </summary>
    public static string ToIso8601(DateTime dt)
    {
        return dt.ToString("yyyy-MM-ddTHH:mm:ss.fffZ");
    }
}

/// <summary>
/// 日志工具类 - 提供结构化日志辅助方法
/// </summary>
public static class LogHelper
{
    public static IDisposable? BeginScope<T>(ILogger<T> logger, params (string Key, object Value)[] properties)
    {
        var state = new Dictionary<string, object?>();
        foreach (var (key, value) in properties)
        {
            state[key] = value;
        }
        return logger.BeginScope(state);
    }

    public static void LogServiceCall<T>(ILogger<T> logger, string serviceName, string operation, long elapsedMs, bool success)
    {
        if (success)
        {
            logger.LogInformation("服务调用成功 {ServiceName}.{Operation} 耗时 {ElapsedMs}ms",
                serviceName, operation, elapsedMs);
        }
        else
        {
            logger.LogWarning("服务调用失败 {ServiceName}.{Operation} 耗时 {ElapsedMs}ms",
                serviceName, operation, elapsedMs);
        }
    }
}
