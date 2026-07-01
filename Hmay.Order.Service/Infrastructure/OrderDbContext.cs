using Hmay.Common.Entity.Entities;
using Microsoft.EntityFrameworkCore;

namespace Hmay.Order.Service.Infrastructure;

/// <summary>
/// 订单服务数据库上下文
/// </summary>
public class OrderDbContext : DbContext
{
    public OrderDbContext(DbContextOptions<OrderDbContext> options) : base(options)
    {
    }

    public DbSet<TOrder> Orders => Set<TOrder>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<TOrder>(e =>
        {
            e.ToTable("biz_order");
            e.HasKey(x => x.Id);
            e.Property(x => x.OrderNo).HasMaxLength(50).IsRequired();
            e.Property(x => x.ReceiverName).HasMaxLength(50).IsRequired();
            e.Property(x => x.ReceiverPhone).HasMaxLength(20).IsRequired();
            e.Property(x => x.ReceiverAddress).HasMaxLength(500).IsRequired();
            e.Property(x => x.Remark).HasMaxLength(500);
            e.HasIndex(x => x.OrderNo).IsUnique();
            e.HasIndex(x => x.UserId);
            e.HasMany(x => x.OrderItems).WithOne(i => i.Order).HasForeignKey(i => i.OrderId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<OrderItem>(e =>
        {
            e.ToTable("biz_order_item");
            e.HasKey(x => x.Id);
            e.Property(x => x.ProductName).HasMaxLength(100).IsRequired();
            e.Property(x => x.ProductSku).HasMaxLength(50);
            e.Property(x => x.ProductImage).HasMaxLength(500);
        });

        // 种子数据
        SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        var now = new DateTime(2024, 6, 1, 0, 0, 0, DateTimeKind.Utc);

        modelBuilder.Entity<TOrder>().HasData(
            new TOrder
			{
                Id = 12345,
                OrderNo = "ORD202406010001",
                UserId = 2,
                ReceiverName = "张三",
                ReceiverPhone = "13800138000",
                ReceiverAddress = "北京市朝阳区建国路88号",
                TotalAmount = 299.00m,
                Status = 2,
                PaymentMethod = 1,
                Remark = "加急配送",
                CreatedAt = now,
                PaidAt = now.AddMinutes(5),
                ShippedAt = now.AddHours(2)
            },
            new TOrder
			{
                Id = 12346,
                OrderNo = "ORD202406010002",
                UserId = 2,
                ReceiverName = "张三",
                ReceiverPhone = "13800138000",
                ReceiverAddress = "北京市朝阳区建国路88号",
                TotalAmount = 1580.00m,
                Status = 1,
                PaymentMethod = 2,
                CreatedAt = now.AddDays(-1),
                PaidAt = now.AddDays(-1).AddMinutes(10)
            },
            new TOrder
			{
                Id = 12347,
                OrderNo = "ORD202406010003",
                UserId = 2,
                ReceiverName = "张三",
                ReceiverPhone = "13800138000",
                ReceiverAddress = "北京市朝阳区建国路88号",
                TotalAmount = 89.90m,
                Status = 3,
                PaymentMethod = 1,
                CreatedAt = now.AddDays(-7),
                PaidAt = now.AddDays(-7).AddMinutes(3),
                ShippedAt = now.AddDays(-6),
                CompletedAt = now.AddDays(-3)
            }
        );

        modelBuilder.Entity<OrderItem>().HasData(
            new OrderItem { Id = 1, OrderId = 12345, ProductName = "无线蓝牙耳机", ProductSku = "BT-001", Quantity = 1, UnitPrice = 199.00m, TotalPrice = 199.00m },
            new OrderItem { Id = 2, OrderId = 12345, ProductName = "手机保护壳", ProductSku = "CASE-001", Quantity = 1, UnitPrice = 100.00m, TotalPrice = 100.00m },
            new OrderItem { Id = 3, OrderId = 12346, ProductName = "智能手表", ProductSku = "WATCH-001", Quantity = 1, UnitPrice = 1580.00m, TotalPrice = 1580.00m },
            new OrderItem { Id = 4, OrderId = 12347, ProductName = "数据线", ProductSku = "CABLE-001", Quantity = 2, UnitPrice = 44.95m, TotalPrice = 89.90m }
        );
    }
}
