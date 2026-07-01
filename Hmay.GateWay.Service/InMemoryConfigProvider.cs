using Yarp.ReverseProxy.Configuration;
using Yarp.ReverseProxy.LoadBalancing;

namespace Hmay.GateWay.Service;

/// <summary>
/// YARP 内存配置提供者 - 支持运行时动态更新集群目标地址
/// </summary>
public class InMemoryConfigProvider : IProxyConfigProvider
{
    private volatile InMemoryConfig _config;

    public InMemoryConfigProvider()
    {
        _config = new InMemoryConfig(GetInitialRoutes(), GetInitialClusters());
    }

    public IProxyConfig GetConfig() => _config;

    /// <summary>
    /// 更新集群目标地址（由 NacosServiceDiscoveryWorker 调用）
    /// 触发 ChangeToken 通知 YARP 重新加载配置
    /// </summary>
    public void UpdateClusters(IReadOnlyList<ClusterConfig> clusters)
    {
        var oldConfig = _config;
        _config = new InMemoryConfig(_config.Routes, clusters);
        oldConfig.SignalChange();
    }

    /// <summary>
    /// 获取当前配置（供服务清单端点使用）
    /// </summary>
    public IProxyConfig GetCurrentConfig() => _config;

    private static IReadOnlyList<RouteConfig> GetInitialRoutes()
    {
        var routes = new List<RouteConfig>
        {
            // 认证服务路由（/api/auth/** → auth-cluster）
            new RouteConfig
            {
                RouteId = "auth-route",
                ClusterId = "auth-cluster",
                Match = new RouteMatch { Path = "/api/auth/{**catch-all}" }
            },
            // 用户管理路由（/api/users/** → auth-cluster）
            new RouteConfig
            {
                RouteId = "users-route",
                ClusterId = "auth-cluster",
                Match = new RouteMatch { Path = "/api/users/{**catch-all}" }
            },
            // 角色管理路由（/api/roles/** → auth-cluster）
            new RouteConfig
            {
                RouteId = "roles-route",
                ClusterId = "auth-cluster",
                Match = new RouteMatch { Path = "/api/roles/{**catch-all}" }
            },
            // 部门管理路由（/api/departments/** → auth-cluster）
            new RouteConfig
            {
                RouteId = "departments-route",
                ClusterId = "auth-cluster",
                Match = new RouteMatch { Path = "/api/departments/{**catch-all}" }
            },
            // 菜单管理路由（/api/menus/** → auth-cluster）
            new RouteConfig
            {
                RouteId = "menus-route",
                ClusterId = "auth-cluster",
                Match = new RouteMatch { Path = "/api/menus/{**catch-all}" }
            },
            // 字典管理路由（/api/dictionaries/** → auth-cluster）
            new RouteConfig
            {
                RouteId = "dictionaries-route",
                ClusterId = "auth-cluster",
                Match = new RouteMatch { Path = "/api/dictionaries/{**catch-all}" }
            },
            // 订单服务路由（/api/orders/** → order-cluster）
            new RouteConfig
            {
                RouteId = "orders-route",
                ClusterId = "order-cluster",
                Match = new RouteMatch { Path = "/api/orders/{**catch-all}" }
            },
            // AI 聊天服务路由（/api/chat/** → aichat-cluster）
            new RouteConfig
            {
                RouteId = "chat-route",
                ClusterId = "aichat-cluster",
                Match = new RouteMatch { Path = "/api/chat/{**catch-all}" }
            }
        };

        return routes;
    }

    private static IReadOnlyList<ClusterConfig> GetInitialClusters()
    {
        return new List<ClusterConfig>
        {
            new ClusterConfig
            {
                ClusterId = "auth-cluster",
                LoadBalancingPolicy = LoadBalancingPolicies.RoundRobin,
                Destinations = new Dictionary<string, DestinationConfig>(StringComparer.OrdinalIgnoreCase)
                {
                    { "destination1", new DestinationConfig { Address = "http://localhost:5001" } }
                }
            },
            new ClusterConfig
            {
                ClusterId = "order-cluster",
                LoadBalancingPolicy = LoadBalancingPolicies.RoundRobin,
                Destinations = new Dictionary<string, DestinationConfig>(StringComparer.OrdinalIgnoreCase)
                {
                    { "destination1", new DestinationConfig { Address = "http://localhost:5002" } }
                }
            },
            new ClusterConfig
            {
                ClusterId = "aichat-cluster",
                LoadBalancingPolicy = LoadBalancingPolicies.RoundRobin,
                Destinations = new Dictionary<string, DestinationConfig>(StringComparer.OrdinalIgnoreCase)
                {
                    { "destination1", new DestinationConfig { Address = "http://localhost:5003" } }
                }
            }
        };
    }

    /// <summary>
    /// 内部可变配置实现，支持信号通知 YARP 重新加载
    /// </summary>
    private class InMemoryConfig : IProxyConfig
    {
        private readonly CancellationTokenSource _cts = new();

        public InMemoryConfig(IReadOnlyList<RouteConfig> routes, IReadOnlyList<ClusterConfig> clusters)
        {
            Routes = routes;
            Clusters = clusters;
            ChangeToken = new Microsoft.Extensions.Primitives.CancellationChangeToken(_cts.Token);
        }

        public IReadOnlyList<RouteConfig> Routes { get; }
        public IReadOnlyList<ClusterConfig> Clusters { get; }
        public Microsoft.Extensions.Primitives.IChangeToken ChangeToken { get; }

        public void SignalChange() => _cts.Cancel();
    }
}
