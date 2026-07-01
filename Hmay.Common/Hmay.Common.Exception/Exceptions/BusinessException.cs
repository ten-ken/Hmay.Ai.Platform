namespace Hmay.Common.Exception.Exceptions;

/// <summary>
/// 业务异常基类
/// </summary>
public class BusinessException : System.Exception
{
    public int ErrorCode { get; set; }

    public BusinessException(string message, int errorCode = 400) : base(message)
    {
        ErrorCode = errorCode;
    }

    public BusinessException(string message, int errorCode, System.Exception innerException)
        : base(message, innerException)
    {
        ErrorCode = errorCode;
    }
}

/// <summary>
/// 未授权异常
/// </summary>
public class UnauthorizedException : BusinessException
{
    public UnauthorizedException(string message = "未授权访问") : base(message, 401) { }
}

/// <summary>
/// 禁止访问异常
/// </summary>
public class ForbiddenException : BusinessException
{
    public ForbiddenException(string message = "禁止访问") : base(message, 403) { }
}

/// <summary>
/// 资源未找到异常
/// </summary>
public class NotFoundException : BusinessException
{
    public NotFoundException(string message = "资源未找到") : base(message, 404) { }
}

/// <summary>
/// 参数验证异常
/// </summary>
public class ValidationException : BusinessException
{
    public IDictionary<string, string[]> ValidationErrors { get; }

    public ValidationException(IDictionary<string, string[]> errors)
        : base("参数验证失败", 422)
    {
        ValidationErrors = errors;
    }

    public ValidationException(string message) : base(message, 422) { }
}

/// <summary>
/// 服务调用异常
/// </summary>
public class ServiceInvocationException : BusinessException
{
    public string ServiceName { get; }

    public ServiceInvocationException(string serviceName, string message, int errorCode = 503)
        : base($"服务 [{serviceName}] 调用失败: {message}", errorCode)
    {
        ServiceName = serviceName;
    }
}

/// <summary>
/// 熔断器打开异常
/// </summary>
public class CircuitBreakerOpenException : BusinessException
{
    public string ServiceName { get; }

    public CircuitBreakerOpenException(string serviceName)
        : base($"服务 [{serviceName}] 熔断器已打开，请稍后重试", 503)
    {
        ServiceName = serviceName;
    }
}
