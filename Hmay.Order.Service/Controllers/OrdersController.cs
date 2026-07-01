using Hmay.Common.Dto.Dtos;
using Hmay.Order.Service.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hmay.Order.Service.Controllers;

/// <summary>
/// 订单控制器
/// </summary>
[ApiController]
[Route("api/orders")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;
    private readonly ILogger<OrdersController> _logger;

    public OrdersController(IOrderService orderService, ILogger<OrdersController> logger)
    {
        _orderService = orderService;
        _logger = logger;
    }

    /// <summary>
    /// 获取订单详情
    /// </summary>
    [HttpGet("{id:long}")]
    public async Task<ApiResult<OrderDto>> GetById(long id)
    {
        var order = await _orderService.GetByIdAsync(id);
        return ApiResult<OrderDto>.Success(order);
    }

    /// <summary>
    /// 根据订单号查询
    /// </summary>
    [HttpGet("no/{orderNo}")]
    public async Task<ApiResult<OrderDto>> GetByOrderNo(string orderNo)
    {
        var order = await _orderService.GetByOrderNoAsync(orderNo);
        return ApiResult<OrderDto>.Success(order);
    }

    /// <summary>
    /// 分页查询订单
    /// </summary>
    [HttpGet]
    public async Task<ApiResult<PagedResult<OrderDto>>> GetPaged([FromQuery] PageRequest request, [FromQuery] long? userId)
    {
        var result = await _orderService.GetPagedAsync(request, userId);
        return ApiResult<PagedResult<OrderDto>>.Success(result);
    }

    /// <summary>
    /// 获取用户的所有订单
    /// </summary>
    [HttpGet("user/{userId:long}")]
    public async Task<ApiResult<List<OrderDto>>> GetByUserId(long userId)
    {
        var orders = await _orderService.GetByUserIdAsync(userId);
        return ApiResult<List<OrderDto>>.Success(orders);
    }

    /// <summary>
    /// 创建订单
    /// </summary>
    [HttpPost]
    public async Task<ApiResult<long>> Create([FromBody] OrderCreateDto dto)
    {
        var currentUserId = GetCurrentUserId();
        var id = await _orderService.CreateAsync(dto, currentUserId);
        return ApiResult<long>.Success(id, "创建订单成功");
    }

    /// <summary>
    /// 更新订单状态
    /// </summary>
    [HttpPut("{id:long}/status")]
    public async Task<ApiResult> UpdateStatus(long id, [FromBody] OrderUpdateDto dto)
    {
        if (dto.Status.HasValue)
        {
            await _orderService.UpdateStatusAsync(id, dto.Status.Value);
        }
        return ApiResult.Success("更新成功");
    }

    /// <summary>
    /// 删除订单
    /// </summary>
    [HttpDelete("{id:long}")]
    public async Task<ApiResult> Delete(long id)
    {
        await _orderService.DeleteAsync(id);
        return ApiResult.Success("删除成功");
    }

    private long GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst("uid")?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !long.TryParse(userIdClaim, out var userId))
        {
            return 0; // 匿名用户
        }
        return userId;
    }
}
