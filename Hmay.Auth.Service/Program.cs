using AspNetCoreRateLimit;
using Hmay.Auth.Service.Infrastructure;
using Hmay.Auth.Service.Repository;
using Hmay.Auth.Service.Security;
using Hmay.Auth.Service.Services;
using Hmay.Common.Const.Constants;
using Hmay.Common.Extension.Extensions;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Nacos.AspNetCore.V2;
using OpenTelemetry;
using OpenTelemetry.Exporter;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Serilog;
using System.Text;

// ========== Serilog 初始化 ==========
Log.Logger = new LoggerConfiguration()
    .Enrich.FromLogContext()
    .Enrich.WithProperty("Service", "hmay-auth-service")
    .WriteTo.Console()
    .WriteTo.File("logs/auth-service-.log", rollingInterval: RollingInterval.Day, retainedFileCountLimit: 7)
    .MinimumLevel.Information()
    .CreateLogger();

try
{
    Log.Information("启动 Hmay.Auth.Service ...");

    var builder = WebApplication.CreateBuilder(args);

    // ========== 配置 ==========
    builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
    builder.Configuration.AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true);

    // ========== Nacos 配置中心（可选启用） ==========
    // 实际部署时启用以下代码从 Nacos 拉取配置
    // builder.Configuration.AddNacosV2Configuration(builder.Configuration.GetSection("NacosConfig"));

    // ========== Serilog ==========
    builder.Host.UseSerilog();

    // ========== 数据库 ==========
    builder.Services.AddDbContext<AuthDbContext>(options =>
    {
        var connStr = builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=auth.db";
        options.UseSqlite(connStr);
        // 生产环境使用 MySQL:
        // options.UseMySql(connStr, ServerVersion.AutoDetect(connStr));
    });

    // ========== JWT 认证 ==========
    var jwtSecret = builder.Configuration["Jwt:SecretKey"]!;
    var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? JwtConstants.ClaimIssuer;
    var jwtAudience = builder.Configuration["Jwt:Audience"] ?? JwtConstants.ClaimAudience;

    builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = jwtIssuer,
                ValidAudience = jwtAudience,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret)),
                ClockSkew = TimeSpan.FromMinutes(1)
            };
        });

    builder.Services.AddAuthorization();

    // ========== 依赖注入 ==========
    builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();
    builder.Services.AddScoped<IUserRepository, UserRepository>();
    builder.Services.AddScoped<IRoleRepository, RoleRepository>();
    builder.Services.AddScoped<IDepartmentRepository, DepartmentRepository>();
    builder.Services.AddScoped<IMenuRepository, MenuRepository>();
    builder.Services.AddScoped<IDictionaryRepository, DictionaryRepository>();
    builder.Services.AddScoped<IAuthService, AuthService>();
    builder.Services.AddScoped<IUserService, UserService>();
    builder.Services.AddScoped<IRoleService, RoleService>();
    builder.Services.AddScoped<IDepartmentService, DepartmentService>();
    builder.Services.AddScoped<IMenuService, MenuService>();
    builder.Services.AddScoped<IDictionaryService, DictionaryService>();

    // ========== 限流 (AspNetCoreRateLimit) ==========
    builder.Services.AddOptions();
    builder.Services.AddMemoryCache();
    builder.Services.Configure<IpRateLimitOptions>(builder.Configuration.GetSection("IpRateLimiting"));
    builder.Services.Configure<IpRateLimitPolicies>(builder.Configuration.GetSection("IpRateLimitPolicies"));
    builder.Services.AddInMemoryRateLimiting();
    builder.Services.AddSingleton<IRateLimitConfiguration, RateLimitConfiguration>();

    // ========== Nacos 服务注册（容错：Nacos 不可用不阻断启动） ==========
    try
    {
        builder.Services.AddNacosAspNet(builder.Configuration, "nacos");
        Log.Information("Nacos 服务注册已启用");
    }
    catch (Exception ex)
    {
        Log.Warning(ex, "Nacos 初始化失败，服务将不注册到 Nacos（降级模式）");
    }

    // ========== OpenTelemetry 链路追踪 (容错：OTLP 端点不可达不阻断启动) ==========
    try
    {
        builder.Services.AddOpenTelemetry()
            .ConfigureResource(resource => resource
                .AddService(
                    serviceName: builder.Configuration["OpenTelemetry:ServiceName"] ?? "hmay-auth-service",
                    serviceVersion: builder.Configuration["OpenTelemetry:ServiceVersion"] ?? "1.0.0",
                    serviceInstanceId: Environment.MachineName))
            .WithTracing(tracing => tracing
                .AddAspNetCoreInstrumentation(opt =>
                {
                    opt.RecordException = true;
                    opt.EnrichWithHttpRequest = (activity, request) =>
                    {
                        var traceId = request.Headers["X-Trace-Id"].FirstOrDefault();
                        if (!string.IsNullOrEmpty(traceId))
                            activity.SetTag("http.request.header.trace_id", traceId);
                    };
                })
                .AddHttpClientInstrumentation()
                .AddOtlpExporter(opt =>
                {
                    opt.Endpoint = new Uri(builder.Configuration["OpenTelemetry:OtlpEndpoint"] ?? "http://localhost:4317");
                    opt.Protocol = OtlpExportProtocol.Grpc;
                }));
        Log.Information("OpenTelemetry 链路追踪已启用");
    }
    catch (Exception ex)
    {
        Log.Warning(ex, "OpenTelemetry 初始化失败，跳过链路追踪");
    }

    // ========== Swagger ==========
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(c =>
    {
        c.SwaggerDoc("v1", new() { Title = "Hmay Auth Service API", Version = "v1" });
        var jwtScheme = new Microsoft.OpenApi.Models.OpenApiSecurityScheme
        {
            Name = "Authorization",
            Description = "JWT Authorization header using the Bearer scheme. Example: \"Bearer {token}\"",
            In = Microsoft.OpenApi.Models.ParameterLocation.Header,
            Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey,
            Scheme = "Bearer"
        };
        c.AddSecurityDefinition("Bearer", jwtScheme);
        c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
        {
            {
                new Microsoft.OpenApi.Models.OpenApiSecurityScheme
                {
                    Reference = new Microsoft.OpenApi.Models.OpenApiReference
                    {
                        Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                        Id = "Bearer"
                    }
                },
                Array.Empty<string>()
            }
        });
    });

    builder.Services.AddControllers();
    builder.Services.AddHttpContextAccessor();

    var app = builder.Build();

    // ========== 数据库初始化 ==========
    using (var scope = app.Services.CreateScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<AuthDbContext>();
        db.Database.EnsureCreated();
        Log.Information("数据库初始化完成");
    }

    // ========== 中间件管道 ==========
    app.UseSerilogRequestLogging();
    app.UseRequestTracing();
    app.UseGlobalExceptionHandler();

    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }

    app.UseIpRateLimiting();
    app.UseAuthentication();
    app.UseAuthorization();
    app.MapControllers();

    Log.Information("Hmay.Auth.Service 启动完成，监听端口: {Port}", builder.Configuration["Service:Port"]);
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Hmay.Auth.Service 启动失败");
}
finally
{
    Log.CloseAndFlush();
}
