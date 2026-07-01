using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Nacos.AspNetCore.V2;
using Yarp.ReverseProxy.Configuration;
using System.Linq;
using Nacos.V2;

namespace Hmay.GateWay.Service;

/// <summary>
/// Nacos 服务发现后台服务 - 定期查询下游服务实例并更新 YARP 集群目标地址
/// Nacos 不可用时不影响网关运行（降级使用静态地址）
/// </summary>
public class NacosServiceDiscoveryWorker : BackgroundService
{
    private readonly InMemoryConfigProvider _configProvider;
    private readonly INacosNamingService _nacosNamingService;
    private readonly ILogger<NacosServiceDiscoveryWorker> _logger;

    // 集群ID → Nacos 服务名 映射
    private static readonly Dictionary<string, string> ClusterToService = new()
    {
        { "auth-cluster", "hmay-auth-service" },
        { "order-cluster", "hmay-order-service" },
        { "aichat-cluster", "hmay-aichat-service" }
    };

    public NacosServiceDiscoveryWorker(
        InMemoryConfigProvider configProvider,
        INacosNamingService nacosNamingService,
        ILogger<NacosServiceDiscoveryWorker> logger)
    {
        _configProvider = configProvider;
        _nacosNamingService = nacosNamingService;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // 启动后等待 Nacos 连接就绪
        await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);

        _logger.LogInformation("Nacos 服务发现后台服务启动，每 10 秒刷新一次下游服务实例");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await RefreshClustersAsync();
            }
            catch (Exception ex)
            {
                _logger.LogDebug(ex, "刷新服务实例失败（Nacos 可能不可用），保留原有地址");
            }

            try
            {
                await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);
            }
            catch { break; }
        }
    }

    private async Task RefreshClustersAsync()
    {
        var currentClusters = _configProvider.GetCurrentConfig().Clusters;
        var newClusters = new List<ClusterConfig>();

        foreach (var cluster in currentClusters)
        {
            if (!ClusterToService.TryGetValue(cluster.ClusterId, out var serviceName))
            {
                newClusters.Add(cluster);
                continue;
            }

            var destinations = new Dictionary<string, DestinationConfig>(StringComparer.OrdinalIgnoreCase);

            try
            {
                var instances = await _nacosNamingService.GetAllInstances(serviceName, "DEFAULT_GROUP");

                if (instances != null && instances.Count > 0)
                {
                    for (int i = 0; i < instances.Count; i++)
                    {
                        var inst = instances[i];
                        var address = $"http://{inst.Ip}:{inst.Port}";
                        destinations[$"destination{i + 1}"] = new DestinationConfig { Address = address };
                    }
                    _logger.LogInformation("集群 {Cluster} 从 Nacos 解析到 {Count} 个实例: {Instances}",
                        cluster.ClusterId, instances.Count, string.Join(", ", destinations.Values.Select(d => d.Address)));
                }
                else
                {
                    // Nacos 中未发现实例，保留原有地址（降级处理）
                    foreach (var kvp in cluster.Destinations)
                        destinations[kvp.Key] = kvp.Value;
                    _logger.LogDebug("集群 {Cluster} 在 Nacos 中未发现实例，保留原有地址", cluster.ClusterId);
                }
            }
            catch (Exception ex)
            {
                // Nacos 查询失败，保留原有地址
                foreach (var kvp in cluster.Destinations)
                    destinations[kvp.Key] = kvp.Value;
                _logger.LogDebug(ex, "集群 {Cluster} 查询 Nacos 失败，保留原有地址", cluster.ClusterId);
            }

            newClusters.Add(cluster with { Destinations = destinations });
        }

        _configProvider.UpdateClusters(newClusters);
    }
}
