using System.ComponentModel.DataAnnotations;

namespace Hmay.Common.Entity.Entities;

/// <summary>
/// 订单实体
/// </summary>
public class TOrder
{
    public long Id { get; set; }

    /// <summary>
    /// 订单号 - 业务唯一标识
    /// </summary>
    [Required, StringLength(50)]
    public string OrderNo { get; set; } = string.Empty;

    /// <summary>
    /// 下单用户ID
    /// </summary>
    public long UserId { get; set; }

    /// <summary>
    /// 收货人姓名
    /// </summary>
    [Required, StringLength(50)]
    public string ReceiverName { get; set; } = string.Empty;

    /// <summary>
    /// 收货电话
    /// </summary>
    [Required, StringLength(20)]
    public string ReceiverPhone { get; set; } = string.Empty;

    /// <summary>
    /// 收货地址
    /// </summary>
    [Required, StringLength(500)]
    public string ReceiverAddress { get; set; } = string.Empty;

    /// <summary>
    /// 订单总金额
    /// </summary>
    public decimal TotalAmount { get; set; }

    /// <summary>
    /// 订单状态: 0-待支付, 1-已支付, 2-已发货, 3-已完成, 4-已取消
    /// </summary>
    public int Status { get; set; }

    /// <summary>
    /// 支付方式: 0-未支付, 1-微信, 2-支付宝, 3-银行卡
    /// </summary>
    public int PaymentMethod { get; set; }

    [StringLength(500)]
    public string? Remark { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public DateTime? PaidAt { get; set; }
    public DateTime? ShippedAt { get; set; }
    public DateTime? CompletedAt { get; set; }

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}

/// <summary>
/// 订单明细实体
/// </summary>
public class OrderItem
{
    public long Id { get; set; }

    public long OrderId { get; set; }

    [Required, StringLength(100)]
    public string ProductName { get; set; } = string.Empty;

    [StringLength(50)]
    public string? ProductSku { get; set; }

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal TotalPrice { get; set; }

    [StringLength(500)]
    public string? ProductImage { get; set; }

    public virtual TOrder Order { get; set; } = null!;
}
