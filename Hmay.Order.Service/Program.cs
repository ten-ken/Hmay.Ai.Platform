using System.Text;
using AspNetCoreRateLimit;
using Hmay.Common.Const.Constants;
using Hmay.Common.Extension.Extensions;
using Hmay.Order.Service.Clients;
using Hmay.Order.Service.Infrastructure;
using Hmay.Order.Service.Repository;
using Hmay.Order.Service.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using OpenTelemetry;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using OpenTelemetry.Exporter;
using Serilog;
using Nacos.AspNetCore.V2;

Log.Logger = new LoggerConfiguration()
    .Enrich.FromLogContext()
    .Enrich.WithProperty("Service", "hmay-order-service")
    .WriteTo.Console()
    .WriteTo.File("logs/order-service-.log", rollingInterval: RollingInterval.Day, retainedFileCountLimit: 7)
    .MinimumLevel.Information()
    .CreateLogger();

try
{
    Log.Information("启动 Hmay.Order.Service ...");

    var builder = WebApplication.CreateBuilder(args);

    builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
    builder.Configuration.AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true);

    builder.Host.UseSerilog();

    // ========== 数据库 ==========
    builder.Services.AddDbContext<OrderDbContext>(options =>
    {
        var connStr = builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=order.db";
        options.UseSqlite(connStr);
    });

    // ========== Repository ==========
    builder.Services.AddScoped<IOrderRepository, OrderRepository>();

    // ========== Services ==========
    builder.Services.AddScoped<IOrderService, OrderService>();

    // ========== HttpClient + Polly 容错策略 ==========
    // 调用 Auth 服务的 HttpClient，配置 Polly 重试、熔断、超时策略
    builder.Services.AddHttpClient<IHmayAuthClient, HmayAuthClient>()
        .AddPolicyHandler((sp, request) =>
        {
            var logger = sp.GetRequiredService<ILogger<HmayAuthClient>>();
            return PollyPolicyFactory.CreateCombinedPolicy(sp.GetRequiredService<IConfiguration>(), logger);
        });

    // ========== JWT 认证 ==========
    var jwtKey = builder.Configuration["Jwt:SecretKey"]!;
    builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = builder.Configuration["Jwt:Issuer"],
                ValidAudience = builder.Configuration["Jwt:Audience"],
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
                ClockSkew = TimeSpan.FromMinutes(1)
            };
        });

    builder.Services.AddAuthorization();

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

    // ========== OpenTelemetry 链路追踪 (容错) ==========
    try
    {
        builder.Services.AddOpenTelemetry()
            .ConfigureResource(r => r
                .AddService(
                    serviceName: builder.Configuration["OpenTelemetry:ServiceName"] ?? "hmay-order-service",
                    serviceVersion: builder.Configuration["OpenTelemetry:ServiceVersion"] ?? "1.0.0",
                    serviceInstanceId: builder.Configuration["Service:Instance"] ?? "order-1"))
            .WithTracing(t => t
                .AddAspNetCoreInstrumentation(opt =>
                {
                    opt.RecordException = true;
                    opt.EnrichWithHttpRequest = (activity, request) =>
                    {
                        activity.SetTag("http.request.header.trace_id", request.Headers["X-Trace-Id"].FirstOrDefault());
                    };
                })
                .AddHttpClientInstrumentation(opt =>
                {
                    opt.EnrichWithHttpRequestMessage = (activity, request) =>
                    {
                        activity.SetTag("http.request.header.target_service", "hmay-auth-service");
                    };
                    opt.RecordException = true;
                })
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

    // ========== 限流 ==========
    builder.Services.AddOptions();
    builder.Services.AddMemoryCache();
    builder.Services.Configure<IpRateLimitOptions>(builder.Configuration.GetSection("IpRateLimiting"));
    builder.Services.Configure<IpRateLimitPolicies>(builder.Configuration.GetSection("IpRateLimitPolicies"));
    builder.Services.AddInMemoryRateLimiting();
    builder.Services.AddSingleton<IRateLimitConfiguration, RateLimitConfiguration>();

    // ========== Swagger ==========
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(c =>
    {
        c.SwaggerDoc("v1", new() { Title = "Hmay Order Service API", Version = "v1" });
        var jwtScheme = new Microsoft.OpenApi.Models.OpenApiSecurityScheme
        {
            Name = "Authorization",
            Description = "JWT Bearer Token",
            In = Microsoft.OpenApi.Models.ParameterLocation.Header,
            Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT"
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
        var db = scope.ServiceProvider.GetRequiredService<OrderDbContext>();
        db.Database.EnsureCreated();
        Log.Information("订单数据库初始化完成");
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

    Log.Information("Hmay.Order.Service 启动完成，监听端口: {Port}", builder.Configuration["Service:Port"]);
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Hmay.Order.Service 启动失败");
}
finally
{
    Log.CloseAndFlush();
}
