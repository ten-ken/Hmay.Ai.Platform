using Hmay.Auth.Service.Infrastructure;
using Hmay.Common.Entity.Entities;
using Microsoft.EntityFrameworkCore;

namespace Hmay.Auth.Service.Repository;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(long id);
    Task<User?> GetByUsernameAsync(string username);
    Task<User?> GetWithDetailsAsync(long id);
    Task<(List<User> items, int total)> GetPagedAsync(int pageIndex, int pageSize, string? keyword);
    Task<long> AddAsync(User user);
    Task UpdateAsync(User user);
    Task DeleteAsync(long id);
    Task AssignRolesAsync(long userId, List<long> roleIds);
    Task<List<Role>> GetUserRolesAsync(long userId);
}

public class UserRepository : IUserRepository
{
    private readonly AuthDbContext _db;

    public UserRepository(AuthDbContext db)
    {
        _db = db;
    }

    public async Task<User?> GetByIdAsync(long id)
    {
        return await _db.Users.FindAsync(id);
    }

    public async Task<User?> GetByUsernameAsync(string username)
    {
        return await _db.Users.FirstOrDefaultAsync(u => u.Username == username);
    }

    public async Task<User?> GetWithDetailsAsync(long id)
    {
        return await _db.Users
            .Include(u => u.Department)
            .Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.Id == id);
    }

    public async Task<(List<User> items, int total)> GetPagedAsync(int pageIndex, int pageSize, string? keyword)
    {
        var query = _db.Users.Include(u => u.Department).AsQueryable();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            query = query.Where(u => u.Username.Contains(keyword) || u.Nickname!.Contains(keyword) || u.Email!.Contains(keyword));
        }

        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(u => u.CreatedAt)
            .Skip((pageIndex - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, total);
    }

    public async Task<long> AddAsync(User user)
    {
        user.CreatedAt = DateTime.UtcNow;
        _db.Users.Add(user);
        await _db.SaveChangesAsync();
        return user.Id;
    }

    public async Task UpdateAsync(User user)
    {
        user.UpdatedAt = DateTime.UtcNow;
        _db.Users.Update(user);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(long id)
    {
        var user = await _db.Users.FindAsync(id);
        if (user != null)
        {
            user.Status = 0;
            user.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
        }
    }

    public async Task AssignRolesAsync(long userId, List<long> roleIds)
    {
        var existing = await _db.UserRoles.Where(ur => ur.UserId == userId).ToListAsync();
        _db.UserRoles.RemoveRange(existing);

        foreach (var roleId in roleIds)
        {
            _db.UserRoles.Add(new UserRole { UserId = userId, RoleId = roleId });
        }
        await _db.SaveChangesAsync();
    }

    public async Task<List<Role>> GetUserRolesAsync(long userId)
    {
        return await _db.UserRoles
            .Where(ur => ur.UserId == userId)
            .Select(ur => ur.Role)
            .ToListAsync();
    }
}

public interface IRoleRepository
{
    Task<Role?> GetByIdAsync(long id);
    Task<List<Role>> GetAllAsync();
    Task<long> AddAsync(Role role);
    Task UpdateAsync(Role role);
    Task DeleteAsync(long id);
    Task AssignMenusAsync(long roleId, List<long> menuIds);
    Task<List<Menu>> GetRoleMenusAsync(long roleId);
}

public class RoleRepository : IRoleRepository
{
    private readonly AuthDbContext _db;

    public RoleRepository(AuthDbContext db) => _db = db;

    public async Task<Role?> GetByIdAsync(long id) => await _db.Roles.FindAsync(id);

    public async Task<List<Role>> GetAllAsync() => await _db.Roles.Where(r => r.Status == 1).ToListAsync();

    public async Task<long> AddAsync(Role role)
    {
        role.CreatedAt = DateTime.UtcNow;
        _db.Roles.Add(role);
        await _db.SaveChangesAsync();
        return role.Id;
    }

    public async Task UpdateAsync(Role role)
    {
        role.UpdatedAt = DateTime.UtcNow;
        _db.Roles.Update(role);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(long id)
    {
        var role = await _db.Roles.FindAsync(id);
        if (role != null)
        {
            role.Status = 0;
            await _db.SaveChangesAsync();
        }
    }

    public async Task AssignMenusAsync(long roleId, List<long> menuIds)
    {
        var existing = await _db.RoleMenus.Where(rm => rm.RoleId == roleId).ToListAsync();
        _db.RoleMenus.RemoveRange(existing);

        foreach (var menuId in menuIds)
        {
            _db.RoleMenus.Add(new RoleMenu { RoleId = roleId, MenuId = menuId });
        }
        await _db.SaveChangesAsync();
    }

    public async Task<List<Menu>> GetRoleMenusAsync(long roleId)
    {
        return await _db.RoleMenus
            .Where(rm => rm.RoleId == roleId)
            .Select(rm => rm.Menu)
            .ToListAsync();
    }
}

public interface IDepartmentRepository
{
    Task<Department?> GetByIdAsync(long id);
    Task<List<Department>> GetAllAsync();
    Task<long> AddAsync(Department dept);
    Task UpdateAsync(Department dept);
    Task DeleteAsync(long id);
}

public class DepartmentRepository : IDepartmentRepository
{
    private readonly AuthDbContext _db;
    public DepartmentRepository(AuthDbContext db) => _db = db;

    public async Task<Department?> GetByIdAsync(long id) => await _db.Departments.FindAsync(id);

    public async Task<List<Department>> GetAllAsync() =>
        await _db.Departments.Where(d => d.Status == 1).OrderBy(d => d.Sort).ToListAsync();

    public async Task<long> AddAsync(Department dept)
    {
        dept.CreatedAt = DateTime.UtcNow;
        _db.Departments.Add(dept);
        await _db.SaveChangesAsync();
        return dept.Id;
    }

    public async Task UpdateAsync(Department dept)
    {
        dept.UpdatedAt = DateTime.UtcNow;
        _db.Departments.Update(dept);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(long id)
    {
        var dept = await _db.Departments.FindAsync(id);
        if (dept != null)
        {
            dept.Status = 0;
            await _db.SaveChangesAsync();
        }
    }
}

public interface IMenuRepository
{
    Task<Menu?> GetByIdAsync(long id);
    Task<List<Menu>> GetAllAsync();
    Task<List<Menu>> GetUserMenusAsync(long userId);
    Task<List<string>> GetUserPermissionsAsync(long userId);
    Task<long> AddAsync(Menu menu);
    Task UpdateAsync(Menu menu);
    Task DeleteAsync(long id);
}

public class MenuRepository : IMenuRepository
{
    private readonly AuthDbContext _db;
    public MenuRepository(AuthDbContext db) => _db = db;

    public async Task<Menu?> GetByIdAsync(long id) => await _db.Menus.FindAsync(id);

    public async Task<List<Menu>> GetAllAsync() =>
        await _db.Menus.Where(m => m.Status == 1).OrderBy(m => m.Sort).ToListAsync();

    public async Task<List<Menu>> GetUserMenusAsync(long userId)
    {
        return await _db.UserRoles
            .Where(ur => ur.UserId == userId)
            .SelectMany(ur => ur.Role.RoleMenus)
            .Select(rm => rm.Menu)
            .Where(m => m.Status == 1 && m.MenuType <= 1)
            .Distinct()
            .OrderBy(m => m.Sort)
            .ToListAsync();
    }

    public async Task<List<string>> GetUserPermissionsAsync(long userId)
    {
        return await _db.UserRoles
            .Where(ur => ur.UserId == userId)
            .SelectMany(ur => ur.Role.RoleMenus)
            .Select(rm => rm.Menu.Permission)
            .Where(p => p != null)
            .Distinct()
            .Cast<string>()
            .ToListAsync();
    }

    public async Task<long> AddAsync(Menu menu)
    {
        menu.CreatedAt = DateTime.UtcNow;
        _db.Menus.Add(menu);
        await _db.SaveChangesAsync();
        return menu.Id;
    }

    public async Task UpdateAsync(Menu menu)
    {
        menu.UpdatedAt = DateTime.UtcNow;
        _db.Menus.Update(menu);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(long id)
    {
        var menu = await _db.Menus.FindAsync(id);
        if (menu != null)
        {
            menu.Status = 0;
            await _db.SaveChangesAsync();
        }
    }
}

public interface IDictionaryRepository
{
    Task<Dictionary?> GetByIdAsync(long id);
    Task<List<Dictionary>> GetByCodeAsync(string dictCode);
    Task<List<Dictionary>> GetAllAsync();
    Task<long> AddAsync(Dictionary dict);
    Task UpdateAsync(Dictionary dict);
    Task DeleteAsync(long id);
}

public class DictionaryRepository : IDictionaryRepository
{
    private readonly AuthDbContext _db;
    public DictionaryRepository(AuthDbContext db) => _db = db;

    public async Task<Dictionary?> GetByIdAsync(long id) => await _db.Dictionaries.FindAsync(id);

    public async Task<List<Dictionary>> GetByCodeAsync(string dictCode) =>
        await _db.Dictionaries
            .Where(d => d.DictCode == dictCode && d.Status == 1)
            .OrderBy(d => d.Sort)
            .ToListAsync();

    public async Task<List<Dictionary>> GetAllAsync() =>
        await _db.Dictionaries.Where(d => d.Status == 1).OrderBy(d => d.DictCode).ThenBy(d => d.Sort).ToListAsync();

    public async Task<long> AddAsync(Dictionary dict)
    {
        dict.CreatedAt = DateTime.UtcNow;
        _db.Dictionaries.Add(dict);
        await _db.SaveChangesAsync();
        return dict.Id;
    }

    public async Task UpdateAsync(Dictionary dict)
    {
        dict.UpdatedAt = DateTime.UtcNow;
        _db.Dictionaries.Update(dict);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(long id)
    {
        var dict = await _db.Dictionaries.FindAsync(id);
        if (dict != null)
        {
            dict.Status = 0;
            await _db.SaveChangesAsync();
        }
    }
}
