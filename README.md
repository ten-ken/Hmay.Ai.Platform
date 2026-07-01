# Hmay 微服务架构系统

基于 **.NET 8.0** 的微服务架构系统，集成 YARP 聚合网关、服务注册与发现、链路追踪、服务容错、AI 智能客服、Vue 3 前端等核心能力。**无需 Kubernetes，开箱即跑。**

## 技术栈

| 组件 | 技术选型 | 说明 |
|------|---------|------|
| **聚合网关** | YARP 2.2 (Yet Another Reverse Proxy) | 流量入口、路由转发、负载均衡，C# 实现，与业务服务同构 |
| 服务注册与发现 | Nacos 2.4 | 服务治理，网关动态发现下游实例 |
| 链路追踪 | SkyWalking + OpenTelemetry | 分布式追踪 |
| 服务容错 | Polly + AspNetCoreRateLimit | 重试、熔断、限流 |
| AI 聊天 | Microsoft Agent Framework (Semantic Kernel) | 智能客服，支持 Function Calling |
| 开发框架 | .NET 8.0 / ASP.NET Core | 微服务基础 |
| 数据库 | SQLite (开发) / MySQL (生产) | EF Core ORM |
| 认证授权 | JWT Bearer | 无状态认证 |
| 前端 | Vue 3 + Vite + Tailwind CSS + Pinia | SPA 管理后台 |
| 日志 | Serilog | 结构化日志 |

## 架构图

```
┌─────────────┐     ┌──────────────────────┐     ┌─────────────────────────────────────┐
│  hmay-ui    │────▶│  Hmay.GateWay.Service│────▶│  Nacos (服务注册与发现)              │
│  Vue3 前端  │ /api│  YARP 网关 (8000)    │     │  (8848)                             │
│  (15173)    │     └──────────┬───────────┘     └─────────────────────────────────────┘
└─────────────┘                │ 动态路由
                               ├──────────────▶ Hmay.Auth.Service  (5001)  认证授权
                               ├──────────────▶ Hmay.Order.Service (5002)  订单管理
                               └──────────────▶ Hmay.AIChat.Service(5003)  AI 智能客服
                                       │
                                       ▼
                               ┌──────────────────┐
                               │ SkyWalking OAP   │  链路追踪
                               │ (11800/12800)    │
                               └──────────────────┘
```

**请求链路**：前端 `hmay-ui` → YARP 网关 (8000) → 业务服务 (5001/5002/5003)
**服务发现**：网关启动时注册到 Nacos，并定期从 Nacos 拉取下游服务实例列表，动态更新 YARP 集群目标地址

## 项目结构

```
Hmay/
├── Hmay.Common/                    # 公共库
│   ├── Hmay.Common.Entity/         # 公共实体 (User, Role, Department, Menu, Dictionary, Order)
│   ├── Hmay.Common.Dto/            # 数据传输对象
│   ├── Hmay.Common.Exception/      # 自定义异常
│   ├── Hmay.Common.Helper/         # 工具类 (密码、时间、日志)
│   ├── Hmay.Common.Const/          # 常量定义
│   └── Hmay.Common.Extension/      # 扩展方法 (中间件、集合、字符串)
├── Hmay.GateWay.Service/           # ✨ YARP 聚合网关 (端口 8000)
│   ├── Program.cs                  # 启动配置 (YARP + Nacos 注册 + OpenTelemetry)
│   ├── InMemoryConfigProvider.cs   # YARP 动态配置提供者
│   ├── NacosServiceDiscoveryWorker.cs  # Nacos 服务发现后台服务
│   └── appsettings.json            # YARP 路由与集群配置
├── Hmay.Auth.Service/              # 认证授权服务 (端口 5001)
│   ├── Controllers/                # Auth/User/Role/Department/Menu/Dictionary 控制器
│   ├── Services/                   # 业务逻辑层
│   ├── Repository/                 # 数据访问层
│   ├── Infrastructure/             # AuthDbContext
│   └── Security/                   # JWT Token 服务
├── Hmay.Order.Service/             # 订单服务 (端口 5002)
│   ├── Controllers/                # Orders 控制器
│   ├── Services/                   # 订单业务逻辑
│   ├── Repository/                 # 订单数据访问
│   ├── Infrastructure/             # OrderDbContext
│   └── Clients/                    # HmayAuthClient (调用认证服务)
├── Hmay.AIChat.Service/            # AI 聊天服务 (端口 5003)
│   ├── Controllers/                # Chat 控制器
│   ├── Agents/                     # CustomerSupportAgent (Semantic Kernel)
│   └── Clients/                    # HmayOrderClient (调用订单服务)
├── hmay-ui/                        # ✨ Vue 3 前端
│   ├── src/api/                    # API 调用层 (统一 /api 前缀走网关)
│   ├── src/views/                  # 页面 (登录/工作台/订单/AI客服/用户/角色/部门/菜单/字典)
│   ├── src/stores/                 # Pinia 状态管理
│   ├── src/router/                 # 路由配置
│   └── vite.config.js              # Vite 配置 (代理 /api → 网关 8000)
├── otel-collector/                 # OpenTelemetry Collector 配置
├── docker-compose.yml              # Docker 编排
└── Hmay.sln                        # 解决方案文件
```

## YARP 网关详解

### 为什么用 YARP 替代 APISIX？

| 对比项 | APISIX | YARP |
|--------|--------|------|
| 语言 | Lua + Nginx | C# .NET |
| 与业务同构 | 否（独立技术栈） | **是（与业务服务同构）** |
| 配置方式 | etcd + Admin API | **appsettings.json + 代码** |
| 服务发现 | 需额外插件 | **原生支持 + Nacos 集成** |
| K8s 依赖 | 需 etcd | **无需 etcd，单进程即可运行** |
| 调试体验 | 需要独立日志系统 | **与业务服务统一 Serilog + OpenTelemetry** |

### 网关路由规则

所有前端请求统一以 `/api` 前缀访问网关，网关按路径转发到对应集群：

| 前端请求路径 | 转发目标 | 说明 |
|---|---|---|
| `/api/auth/**` | auth-cluster → Hmay.Auth.Service:5001 | 登录、用户信息 |
| `/api/users/**` | auth-cluster → Hmay.Auth.Service:5001 | 用户管理 |
| `/api/roles/**` | auth-cluster → Hmay.Auth.Service:5001 | 角色管理 |
| `/api/departments/**` | auth-cluster → Hmay.Auth.Service:5001 | 部门管理 |
| `/api/menus/**` | auth-cluster → Hmay.Auth.Service:5001 | 菜单管理 |
| `/api/dictionaries/**` | auth-cluster → Hmay.Auth.Service:5001 | 字典管理 |
| `/api/orders/**` | order-cluster → Hmay.Order.Service:5002 | 订单管理 |
| `/api/chat/**` | aichat-cluster → Hmay.AIChat.Service:5003 | AI 客服 |

### Nacos 动态服务发现

网关 `NacosServiceDiscoveryWorker` 后台服务每 10 秒从 Nacos 拉取下游服务实例列表，动态更新 YARP 集群目标地址：

```csharp
// 集群ID → Nacos 服务名 映射
private static readonly Dictionary<string, string> ClusterToService = new()
{
    { "auth-cluster", "hmay-auth-service" },
    { "order-cluster", "hmay-order-service" },
    { "aichat-cluster", "hmay-aichat-service" }
};

// 定期查询 Nacos 并更新 YARP 配置
var instances = await _nacosNamingService.GetAllInstances(serviceName);
// 更新 _configProvider.UpdateClusters(newClusters);
```

**降级策略**：当 Nacos 中未发现实例时，保留 appsettings.json 中的默认地址（localhost:5001/5002/5003），确保即使 Nacos 不可用网关也能工作。

## 快速启动

### 方式一：本地开发（推荐，无需 Docker）

```bash
# 1. 启动 Nacos（ standalone 模式）
docker run -d --name nacos -p 8848:8848 -p 9848:9848 \
  -e MODE=standalone nacos/nacos-server:v2.4.0

# 2. 启动 4 个后端服务（分别在 4 个终端）
cd Hmay.Auth.Service    && dotnet run --urls=http://localhost:5001
cd Hmay.Order.Service   && dotnet run --urls=http://localhost:5002
cd Hmay.AIChat.Service  && dotnet run --urls=http://localhost:5003
cd Hmay.GateWay.Service && dotnet run --urls=http://localhost:8000

# 3. 启动前端
cd hmay-ui && npm install && npm run dev
# 访问 http://localhost:15173
```

### 方式二：Docker Compose 一键部署

```bash
docker-compose up -d
# 前端需单独构建：cd hmay-ui && npm run build
```

### 默认账号

| 用户名 | 密码 | 角色 |
|--------|------|------|
| admin | admin123 | 超级管理员 |
| customer | user123 | 普通客户 |

## 前端接口对齐说明

前端所有 API 调用统一以 `/api` 前缀访问网关，由 vite 代理转发到网关 8000 端口：

```js
// vite.config.js
server: {
  proxy: {
    '/api': { target: 'http://127.0.0.1:8000', changeOrigin: true }
  }
}
```

### 接口对应关系

| 前端 API | 后端接口 | 说明 |
|---|---|---|
| `POST /api/auth/login` | Auth: `POST /api/auth/login` | 登录，返回 `{ token, user }` |
| `GET /api/auth/userinfo` | Auth: `GET /api/auth/userinfo` | 当前用户信息 |
| `GET /api/users` | Auth: `GET /api/users` | 用户分页 (pageIndex/pageSize) |
| `GET /api/roles` | Auth: `GET /api/roles` | 角色分页 |
| `GET /api/departments` | Auth: `GET /api/departments` | 部门列表 |
| `GET /api/menus/tree` | Auth: `GET /api/menus/tree` | 菜单树 |
| `GET /api/dictionaries` | Auth: `GET /api/dictionaries` | 字典列表 |
| `GET /api/orders` | Order: `GET /api/orders` | 订单分页 |
| `POST /api/orders` | Order: `POST /api/orders` | 创建订单 |
| `PUT /api/orders/{id}/status` | Order: `PUT /api/orders/{id}/status` | 更新订单状态 |
| `POST /api/chat` | AIChat: `POST /api/chat` | AI 客服对话 |

### 返回结构统一为 ApiResult

```json
{
  "code": 200,
  "message": "Success",
  "data": { ... },
  "timestamp": "2024-06-30T12:00:00Z"
}
```

分页接口返回 `PagedResult<T>`：
```json
{
  "code": 200,
  "data": {
    "items": [...],
    "total": 100,
    "pageIndex": 1,
    "pageSize": 10
  }
}
```

## 配置说明

### 环境变量

| 变量名 | 说明 | 默认值 |
|--------|------|--------|
| `ASPNETCORE_ENVIRONMENT` | 运行环境 | Development |
| `nacos__ServerAddresses__0` | Nacos 地址 | http://localhost:8848 |
| `nacos__ServiceName` | 当前服务在 Nacos 中的注册名 | 各服务不同 |
| `OTel__OtlpEndpoint` | OpenTelemetry 上报地址 | http://localhost:4317 |
| `OPENAI_API_KEY` | OpenAI API Key (AIChat) | - |
| `VITE_API_BASE` | 前端网关地址（生产环境） | 空（同源代理） |

### 切换数据库

开发环境默认使用 SQLite（零配置），生产环境切换 MySQL：

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=mysql;Port=3306;Database=hmay_auth;Uid=root;Pwd=123456;"
  }
}
```

## 许可证

MIT License
