using Hmay.Common.Entity.Entities;
using Microsoft.EntityFrameworkCore;

namespace Hmay.Auth.Service.Infrastructure;

/// <summary>
/// 认证服务数据库上下文
/// </summary>
public class AuthDbContext : DbContext
{
    public AuthDbContext(DbContextOptions<AuthDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<Menu> Menus => Set<Menu>();
    public DbSet<Dictionary> Dictionaries => Set<Dictionary>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<RoleMenu> RoleMenus => Set<RoleMenu>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User 配置
        modelBuilder.Entity<User>(e =>
        {
            e.ToTable("sys_user");
            e.HasKey(x => x.Id);
            e.Property(x => x.Username).HasMaxLength(50).IsRequired();
            e.Property(x => x.PasswordHash).HasMaxLength(255).IsRequired();
            e.Property(x => x.Email).HasMaxLength(100);
            e.Property(x => x.Phone).HasMaxLength(20);
            e.Property(x => x.Nickname).HasMaxLength(50);
            e.Property(x => x.Avatar).HasMaxLength(255);
            e.HasIndex(x => x.Username).IsUnique();
            e.HasOne(x => x.Department)
                .WithMany(d => d.Users)
                .HasForeignKey(x => x.DepartmentId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // Role 配置
        modelBuilder.Entity<Role>(e =>
        {
            e.ToTable("sys_role");
            e.HasKey(x => x.Id);
            e.Property(x => x.RoleName).HasMaxLength(50).IsRequired();
            e.Property(x => x.RoleCode).HasMaxLength(50).IsRequired();
            e.HasIndex(x => x.RoleCode).IsUnique();
        });

        // Department 配置
        modelBuilder.Entity<Department>(e =>
        {
            e.ToTable("sys_department");
            e.HasKey(x => x.Id);
            e.Property(x => x.DeptName).HasMaxLength(100).IsRequired();
            e.Property(x => x.DeptCode).HasMaxLength(50);
            e.HasIndex(x => x.DeptCode).IsUnique();
        });

        // Menu 配置
        modelBuilder.Entity<Menu>(e =>
        {
            e.ToTable("sys_menu");
            e.HasKey(x => x.Id);
            e.Property(x => x.MenuName).HasMaxLength(50).IsRequired();
            e.Property(x => x.Path).HasMaxLength(100);
            e.Property(x => x.Component).HasMaxLength(100);
            e.Property(x => x.Permission).HasMaxLength(100);
        });

        // Dictionary 配置
        modelBuilder.Entity<Dictionary>(e =>
        {
            e.ToTable("sys_dictionary");
            e.HasKey(x => x.Id);
            e.Property(x => x.DictCode).HasMaxLength(50).IsRequired();
            e.Property(x => x.DictName).HasMaxLength(100).IsRequired();
            e.Property(x => x.ItemValue).HasMaxLength(100).IsRequired();
            e.Property(x => x.ItemText).HasMaxLength(200);
        });

        // UserRole 关联
        modelBuilder.Entity<UserRole>(e =>
        {
            e.ToTable("sys_user_role");
            e.HasKey(x => new { x.UserId, x.RoleId });
            e.HasOne(x => x.User).WithMany(u => u.UserRoles).HasForeignKey(x => x.UserId);
            e.HasOne(x => x.Role).WithMany(r => r.UserRoles).HasForeignKey(x => x.RoleId);
        });

        // RoleMenu 关联
        modelBuilder.Entity<RoleMenu>(e =>
        {
            e.ToTable("sys_role_menu");
            e.HasKey(x => new { x.RoleId, x.MenuId });
            e.HasOne(x => x.Role).WithMany(r => r.RoleMenus).HasForeignKey(x => x.RoleId);
            e.HasOne(x => x.Menu).WithMany(m => m.RoleMenus).HasForeignKey(x => x.MenuId);
        });

        // 种子数据
        SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        // 部门
        modelBuilder.Entity<Department>().HasData(
            new Department { Id = 1, DeptName = "总公司", DeptCode = "HQ", Sort = 1, Status = 1 },
            new Department { Id = 2, DeptName = "技术部", DeptCode = "TECH", ParentId = 1, Sort = 1, Status = 1 },
            new Department { Id = 3, DeptName = "客服部", DeptCode = "CS", ParentId = 1, Sort = 2, Status = 1 }
        );

        // 角色
        modelBuilder.Entity<Role>().HasData(
            new Role { Id = 1, RoleName = "超级管理员", RoleCode = "admin", Description = "系统超级管理员", Status = 1 },
            new Role { Id = 2, RoleName = "普通用户", RoleCode = "user", Description = "普通注册用户", Status = 1 },
            new Role { Id = 3, RoleName = "客服", RoleCode = "customer_service", Description = "客服人员", Status = 1 }
        );

        // 菜单
        modelBuilder.Entity<Menu>().HasData(
            new Menu { Id = 1, MenuName = "系统管理", Path = "/system", Icon = "setting", MenuType = 0, Sort = 1, Status = 1 },
            new Menu { Id = 2, MenuName = "用户管理", Path = "/system/users", Component = "system/users/index", MenuType = 1, ParentId = 1, Permission = "user:view", Sort = 1, Status = 1 },
            new Menu { Id = 3, MenuName = "新增用户", MenuType = 2, ParentId = 2, Permission = "user:add", Sort = 1, Status = 1 },
            new Menu { Id = 4, MenuName = "编辑用户", MenuType = 2, ParentId = 2, Permission = "user:edit", Sort = 2, Status = 1 },
            new Menu { Id = 5, MenuName = "删除用户", MenuType = 2, ParentId = 2, Permission = "user:delete", Sort = 3, Status = 1 },
            new Menu { Id = 6, MenuName = "订单管理", Path = "/orders", Component = "orders/index", MenuType = 1, Permission = "order:view", Sort = 2, Status = 1 }
        );

        // 用户 (密码: admin123)
        modelBuilder.Entity<User>().HasData(
            new User
            {
                Id = 1,
                Username = "admin",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123", workFactor: 12),
                Email = "admin@hmay.com",
                Nickname = "超级管理员",
                DepartmentId = 2,
                Status = 1,
                CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new User
            {
                Id = 2,
                Username = "customer",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("user123", workFactor: 12),
                Email = "customer@hmay.com",
                Nickname = "测试客户",
                DepartmentId = 3,
                Status = 1,
                CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            }
        );

        // 用户-角色关联
        modelBuilder.Entity<UserRole>().HasData(
            new UserRole { UserId = 1, RoleId = 1 },
            new UserRole { UserId = 2, RoleId = 2 }
        );

        // 角色-菜单关联
        modelBuilder.Entity<RoleMenu>().HasData(
            new RoleMenu { RoleId = 1, MenuId = 1 },
            new RoleMenu { RoleId = 1, MenuId = 2 },
            new RoleMenu { RoleId = 1, MenuId = 3 },
            new RoleMenu { RoleId = 1, MenuId = 4 },
            new RoleMenu { RoleId = 1, MenuId = 5 },
            new RoleMenu { RoleId = 1, MenuId = 6 },
            new RoleMenu { RoleId = 2, MenuId = 6 }
        );
    }
}
