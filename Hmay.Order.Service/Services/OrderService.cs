using Hmay.Common.Const.Constants;
using Hmay.Common.Dto.Dtos;
using Hmay.Common.Entity.Entities;
using Hmay.Common.Exception.Exceptions;
using Hmay.Order.Service.Clients;
using Hmay.Order.Service.Repository;

namespace Hmay.Order.Service.Services;

public interface IOrderService
{
    Task<OrderDto> GetByIdAsync(long id);
    Task<OrderDto> GetByOrderNoAsync(string orderNo);
    Task<PagedResult<OrderDto>> GetPagedAsync(PageRequest request, long? userId);
    Task<List<OrderDto>> GetByUserIdAsync(long userId);
    Task<long> CreateAsync(OrderCreateDto dto, long currentUserId);
    Task UpdateStatusAsync(long id, int status);
    Task DeleteAsync(long id);
}

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepo;
    private readonly IHmayAuthClient _authClient;
    private readonly ILogger<OrderService> _logger;

    public OrderService(
        IOrderRepository orderRepo,
        IHmayAuthClient authClient,
        ILogger<OrderService> logger)
    {
        _orderRepo = orderRepo;
        _authClient = authClient;
        _logger = logger;
    }

    public async Task<OrderDto> GetByIdAsync(long id)
    {
        var order = await _orderRepo.GetWithItemsAsync(id)
                    ?? throw new NotFoundException($"订单 {id} 不存在");
        return MapToDto(order);
    }

    public async Task<OrderDto> GetByOrderNoAsync(string orderNo)
    {
        var order = await _orderRepo.GetByOrderNoAsync(orderNo)
                    ?? throw new NotFoundException($"订单号 {orderNo} 不存在");
        // 加载明细
        var withItems = await _orderRepo.GetWithItemsAsync(order.Id);
        return MapToDto(withItems!);
    }

    public async Task<PagedResult<OrderDto>> GetPagedAsync(PageRequest request, long? userId)
    {
        var (items, total) = await _orderRepo.GetPagedAsync(request.PageIndex, request.PageSize, userId, request.Keyword);
        return new PagedResult<OrderDto>
        {
            Items = items.Select(MapToDto).ToList(),
            Total = total,
            PageIndex = request.PageIndex,
            PageSize = request.PageSize
        };
    }

    public async Task<List<OrderDto>> GetByUserIdAsync(long userId)
    {
        // 调用 Auth 服务验证用户存在（演示服务间调用）
        try
        {
            var userInfo = await _authClient.GetUserInfoAsync(userId);
            if (userInfo == null)
            {
                _logger.LogWarning("查询用户 {UserId} 订单时，用户不存在", userId);
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "调用 Auth 服务验证用户失败，继续查询订单（降级处理）");
        }

        var orders = await _orderRepo.GetByUserIdAsync(userId);
        return orders.Select(MapToDto).ToList();
    }

    public async Task<long> CreateAsync(OrderCreateDto dto, long currentUserId)
    {
        // 生成订单号
        var orderNo = $"ORD{DateTime.UtcNow:yyyyMMddHHmmss}{Random.Shared.Next(1000, 9999)}";

        var order = new TOrder
		{
            OrderNo = orderNo,
            UserId = currentUserId,
            ReceiverName = dto.ReceiverName,
            ReceiverPhone = dto.ReceiverPhone,
            ReceiverAddress = dto.ReceiverAddress,
            Remark = dto.Remark,
            Status = SystemConstants.OrderStatus.PendingPayment,
            PaymentMethod = 0,
            TotalAmount = dto.Items?.Sum(i => i.TotalPrice) ?? 0,
            OrderItems = dto.Items?.Select(i => new OrderItem
            {
                ProductName = i.ProductName,
                ProductSku = i.ProductSku,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice,
                TotalPrice = i.TotalPrice,
                ProductImage = i.ProductImage
            }).ToList() ?? new List<OrderItem>()
        };

        var id = await _orderRepo.AddAsync(order);
        _logger.LogInformation("创建订单成功 OrderNo={OrderNo} Id={Id} UserId={UserId}", orderNo, id, currentUserId);
        return id;
    }

    public async Task UpdateStatusAsync(long id, int status)
    {
        var order = await _orderRepo.GetByIdAsync(id)
                    ?? throw new NotFoundException($"订单 {id} 不存在");

        order.Status = status;
        var now = DateTime.UtcNow;
        switch (status)
        {
            case SystemConstants.OrderStatus.Paid:
                order.PaidAt = now;
                break;
            case SystemConstants.OrderStatus.Shipped:
                order.ShippedAt = now;
                break;
            case SystemConstants.OrderStatus.Completed:
                order.CompletedAt = now;
                break;
        }

        await _orderRepo.UpdateAsync(order);
        _logger.LogInformation("更新订单状态 Id={Id} Status={Status}", id, status);
    }

    public async Task DeleteAsync(long id)
    {
        await _orderRepo.DeleteAsync(id);
        _logger.LogInformation("删除订单 Id={Id}", id);
    }

    private static OrderDto MapToDto(TOrder order)
    {
        return new OrderDto
        {
            Id = order.Id,
            OrderNo = order.OrderNo,
            UserId = order.UserId,
            ReceiverName = order.ReceiverName,
            ReceiverPhone = order.ReceiverPhone,
            ReceiverAddress = order.ReceiverAddress,
            TotalAmount = order.TotalAmount,
            Status = order.Status,
            StatusText = SystemConstants.OrderStatus.GetText(order.Status),
            PaymentMethod = order.PaymentMethod,
            Remark = order.Remark,
            CreatedAt = order.CreatedAt,
            PaidAt = order.PaidAt,
            ShippedAt = order.ShippedAt,
            CompletedAt = order.CompletedAt,
            Items = order.OrderItems?.Select(i => new OrderItemDto
            {
                Id = i.Id,
                ProductName = i.ProductName,
                ProductSku = i.ProductSku,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice,
                TotalPrice = i.TotalPrice,
                ProductImage = i.ProductImage
            }).ToList() ?? new List<OrderItemDto>()
        };
    }
}
