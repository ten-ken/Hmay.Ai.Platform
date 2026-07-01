using Hmay.Common.Entity.Entities;
using Hmay.Order.Service.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Hmay.Order.Service.Repository;

public interface IOrderRepository
{
    Task<TOrder?> GetByIdAsync(long id);
    Task<TOrder?> GetByOrderNoAsync(string orderNo);
    Task<TOrder?> GetWithItemsAsync(long id);
    Task<(List<TOrder> items, int total)> GetPagedAsync(int pageIndex, int pageSize, long? userId, string? keyword);
    Task<List<TOrder>> GetByUserIdAsync(long userId);
    Task<long> AddAsync(TOrder order);
    Task UpdateAsync(TOrder order);
    Task DeleteAsync(long id);
}

public class OrderRepository : IOrderRepository
{
    private readonly OrderDbContext _db;

    public OrderRepository(OrderDbContext db)
    {
        _db = db;
    }

    public async Task<TOrder?> GetByIdAsync(long id)
    {
        return await _db.Orders.FindAsync(id);
    }

    public async Task<TOrder?> GetByOrderNoAsync(string orderNo)
    {
        return await _db.Orders.FirstOrDefaultAsync(o => o.OrderNo == orderNo);
    }

    public async Task<TOrder?> GetWithItemsAsync(long id)
    {
        return await _db.Orders
            .Include(o => o.OrderItems)
            .FirstOrDefaultAsync(o => o.Id == id);
    }

    public async Task<(List<TOrder> items, int total)> GetPagedAsync(int pageIndex, int pageSize, long? userId, string? keyword)
    {
        var query = _db.Orders.AsQueryable();

        if (userId.HasValue)
            query = query.Where(o => o.UserId == userId.Value);

        if (!string.IsNullOrWhiteSpace(keyword))
            query = query.Where(o => o.OrderNo.Contains(keyword) || o.ReceiverName.Contains(keyword));

        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(o => o.CreatedAt)
            .Skip((pageIndex - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, total);
    }

    public async Task<List<TOrder>> GetByUserIdAsync(long userId)
    {
        return await _db.Orders
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();
    }

    public async Task<long> AddAsync(TOrder order)
    {
        order.CreatedAt = DateTime.UtcNow;
        _db.Orders.Add(order);
        await _db.SaveChangesAsync();
        return order.Id;
    }

    public async Task UpdateAsync(TOrder order)
    {
        order.UpdatedAt = DateTime.UtcNow;
        _db.Orders.Update(order);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(long id)
    {
        var order = await _db.Orders.FindAsync(id);
        if (order != null)
        {
            _db.Orders.Remove(order);
            await _db.SaveChangesAsync();
        }
    }
}
