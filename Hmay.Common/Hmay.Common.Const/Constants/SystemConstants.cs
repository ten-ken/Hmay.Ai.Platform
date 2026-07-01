namespace Hmay.Common.Const.Constants;

/// <summary>
/// 系统常量定义
/// </summary>
public static class SystemConstants
{
    /// <summary>
    /// 服务名称
    /// </summary>
    public static class Services
    {
        public const string AuthService = "hmay-auth-service";
        public const string OrderService = "hmay-order-service";
        public const string AIChatService = "hmay-aichat-service";
    }

    /// <summary>
    /// Nacos 配置
    /// </summary>
    public static class Nacos
    {
        public const string DefaultGroup = "DEFAULT_GROUP";
        public const string DefaultNamespace = "public";
    }

    /// <summary>
    /// HTTP Header 常量
    /// </summary>
    public static class Headers
    {
        public const string Authorization = "Authorization";
        public const string BearerPrefix = "Bearer ";
        public const string TraceId = "X-Trace-Id";
        public const string UserId = "X-User-Id";
        public const string Username = "X-Username";
        public const string TenantId = "X-Tenant-Id";
    }

    /// <summary>
    /// 缓存 Key 前缀
    /// </summary>
    public static class CacheKeys
    {
        public const string UserTokenPrefix = "user:token:";
        public const string UserInfoPrefix = "user:info:";
        public const string UserPermissionsPrefix = "user:perms:";
        public const string OrderDetailPrefix = "order:detail:";
        public const string RateLimitPrefix = "ratelimit:";
    }

    /// <summary>
    /// 订单状态
    /// </summary>
    public static class OrderStatus
    {
        public const int PendingPayment = 0;
        public const int Paid = 1;
        public const int Shipped = 2;
        public const int Completed = 3;
        public const int Cancelled = 4;

        public static string GetText(int status) => status switch
        {
            PendingPayment => "待支付",
            Paid => "已支付",
            Shipped => "已发货",
            Completed => "已完成",
            Cancelled => "已取消",
            _ => "未知"
        };
    }

    /// <summary>
    /// 用户状态
    /// </summary>
    public static class UserStatus
    {
        public const int Disabled = 0;
        public const int Enabled = 1;
    }
}

/// <summary>
/// JWT 相关常量
/// </summary>
public static class JwtConstants
{
    public const string ClaimUserId = "uid";
    public const string ClaimUsername = "uname";
    public const string ClaimRoles = "roles";
    public const string ClaimPermissions = "perms";
    public const string ClaimDepartmentId = "dept";
    public const string ClaimIssuer = "Hmay";
    public const string ClaimAudience = "HmayClients";
}

/// <summary>
/// OpenTelemetry 相关常量
/// </summary>
public static class TelemetryConstants
{
    public const string ServiceName = "service.name";
    public const string ServiceVersion = "service.version";
    public const string ServiceInstance = "service.instance.id";
    public const string ServiceNamespace = "service.namespace";

    public const string OtelExporterOtlpEndpoint = "OTEL_EXPORTER_OTLP_ENDPOINT";
    public const string OtelResourceAttributes = "OTEL_RESOURCE_ATTRIBUTES";
}
