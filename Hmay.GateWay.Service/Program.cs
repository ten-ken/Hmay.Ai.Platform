using Hmay.Common.Extension.Extensions;
using Hmay.GateWay.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Nacos.AspNetCore.V2;
using OpenTelemetry;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Serilog;
using Yarp.ReverseProxy.Configuration;

Log.Logger = new LoggerConfiguration()
    .Enrich.FromLogContext()
    .Enrich.WithProperty("Service", "hmay-gateway-service")
    .WriteTo.Console()
    .WriteTo.File("logs/gateway-service-.log", rollingInterval: RollingInterval.Day, retainedFileCountLimit: 7)
    .MinimumLevel.Information()
    .CreateLogger();

try
{
    Log.Information("启动 Hmay.GateWay.Service ...");

    var builder = WebApplication.CreateBuilder(args);

    builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
    builder.Configuration.AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true);

    builder.Host.UseSerilog();

    // ========== YARP 反向代理 ==========
    // 注册自定义配置提供者（必须在 AddReverseProxy 之前，确保 IProxyConfigProvider 解析到自定义实现）
    builder.Services.AddSingleton<Hmay.GateWay.Service.InMemoryConfigProvider>();
    builder.Services.AddSingleton<IProxyConfigProvider>(sp => sp.GetRequiredService<Hmay.GateWay.Service.InMemoryConfigProvider>());
    builder.Services.AddReverseProxy();

    // ========== Nacos 服务注册（容错：Nacos 不可用不阻断启动） ==========
    try
    {
        builder.Services.AddNacosAspNet(builder.Configuration, "nacos");
        // Nacos 服务发现后台服务：定期拉取下游服务实例并更新 YARP 集群
        builder.Services.AddHostedService<Hmay.GateWay.Service.NacosServiceDiscoveryWorker>();
        Log.Information("Nacos 服务注册与发现已启用");
    }
    catch (Exception ex)
    {
        Log.Warning(ex, "Nacos 初始化失败，网关将使用 appsettings 中的静态地址转发（降级模式）");
    }

    // ========== OpenTelemetry 链路追踪（容错：OTLP 不可达不阻断启动） ==========
    try
    {
        builder.Services.AddOpenTelemetry()
            .ConfigureResource(r => r.AddService(
                serviceName: "hmay-gateway-service",
                serviceVersion: "1.0.0",
                serviceInstanceId: Environment.MachineName))
            .WithTracing(t => t
                .AddAspNetCoreInstrumentation()
                .AddHttpClientInstrumentation()
                .AddOtlpExporter(opt =>
                {
                    opt.Endpoint = new Uri(builder.Configuration["OpenTelemetry:OtlpEndpoint"] ?? "http://localhost:4317");
                    opt.Protocol = OpenTelemetry.Exporter.OtlpExportProtocol.Grpc;
                }));
        Log.Information("OpenTelemetry 链路追踪已启用");
    }
    catch (Exception ex)
    {
        Log.Warning(ex, "OpenTelemetry 初始化失败，跳过链路追踪");
    }

    builder.Services.AddControllers();
    builder.Services.AddHttpContextAccessor();

    var app = builder.Build();

    app.UseSerilogRequestLogging();
    app.UseRequestTracing();
    app.UseGlobalExceptionHandler();

    // 网关自身端点：健康检查
    app.MapGet("/health", () => Results.Ok(new { status = "healthy", service = "hmay-gateway-service", time = DateTime.UtcNow }));

    // 网关自身端点：服务清单（展示当前从 Nacos 发现的所有下游服务实例）
    app.MapGet("/api/gateway/services", async (Hmay.GateWay.Service.InMemoryConfigProvider provider) =>
    {
        var clusters = provider.GetConfig().Clusters;
        var result = clusters.Select(c => new
        {
            clusterId = c.ClusterId,
            loadBalancingPolicy = c.LoadBalancingPolicy,
            destinations = c.Destinations.Select(d => new { name = d.Key, address = d.Value.Address }).ToList()
        });
        return Results.Ok(new { code = 200, data = result, timestamp = DateTime.UtcNow });
    });

    // YARP 反向代理（所有 /api/* 请求转发到下游服务）
    app.MapReverseProxy(pipeline =>
    {
        pipeline.UseLoadBalancing();
    });

    // 设置监听端口 8000
    app.Urls.Add("http://*:8000");

    Log.Information("Hmay.GateWay.Service 启动完成，监听端口: 8000");
    Log.Information("访问 http://localhost:8000/health 查看健康状态");
    Log.Information("访问 http://localhost:8000/api/gateway/services 查看服务清单");
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Hmay.GateWay.Service 启动失败");
}
finally
{
    Log.CloseAndFlush();
}
