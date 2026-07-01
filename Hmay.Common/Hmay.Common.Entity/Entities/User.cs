using System.ComponentModel.DataAnnotations;

namespace Hmay.Common.Entity.Entities;

/// <summary>
/// 用户实体 - 系统用户基础信息
/// </summary>
public class User
{
    public long Id { get; set; }

    [Required, StringLength(50)]
    public string Username { get; set; } = string.Empty;

    [Required, StringLength(255)]
    public string PasswordHash { get; set; } = string.Empty;

    [StringLength(100)]
    public string? Email { get; set; }

    [StringLength(20)]
    public string? Phone { get; set; }

    [StringLength(50)]
    public string? Nickname { get; set; }

    /// <summary>
    /// 头像URL
    /// </summary>
    [StringLength(255)]
    public string? Avatar { get; set; }

    /// <summary>
    /// 部门ID
    /// </summary>
    public long? DepartmentId { get; set; }

    /// <summary>
    /// 状态: 0-禁用, 1-启用
    /// </summary>
    public int Status { get; set; } = 1;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public virtual Department? Department { get; set; }
    public virtual ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
}

/// <summary>
/// 角色实体
/// </summary>
public class Role
{
    public long Id { get; set; }

    [Required, StringLength(50)]
    public string RoleName { get; set; } = string.Empty;

    [Required, StringLength(50)]
    public string RoleCode { get; set; } = string.Empty;

    [StringLength(200)]
    public string? Description { get; set; }

    public int Status { get; set; } = 1;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    public virtual ICollection<RoleMenu> RoleMenus { get; set; } = new List<RoleMenu>();
}

/// <summary>
/// 部门实体
/// </summary>
public class Department
{
    public long Id { get; set; }

    [Required, StringLength(100)]
    public string DeptName { get; set; } = string.Empty;

    [StringLength(50)]
    public string? DeptCode { get; set; }

    public long? ParentId { get; set; }

    public int Sort { get; set; }

    [StringLength(200)]
    public string? Description { get; set; }

    public int Status { get; set; } = 1;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}

/// <summary>
/// 菜单实体 - 系统菜单与权限
/// </summary>
public class Menu
{
    public long Id { get; set; }

    [Required, StringLength(50)]
    public string MenuName { get; set; } = string.Empty;

    [StringLength(100)]
    public string? Path { get; set; }

    [StringLength(100)]
    public string? Component { get; set; }

    [StringLength(100)]
    public string? Icon { get; set; }

    /// <summary>
    /// 菜单类型: 0-目录, 1-菜单, 2-按钮
    /// </summary>
    public int MenuType { get; set; }

    /// <summary>
    /// 权限标识，如 user:add, user:edit
    /// </summary>
    [StringLength(100)]
    public string? Permission { get; set; }

    public long? ParentId { get; set; }

    public int Sort { get; set; }

    public int Status { get; set; } = 1;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<RoleMenu> RoleMenus { get; set; } = new List<RoleMenu>();
}

/// <summary>
/// 字典实体 - 系统通用字典
/// </summary>
public class Dictionary
{
    public long Id { get; set; }

    [Required, StringLength(50)]
    public string DictCode { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string DictName { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string ItemValue { get; set; } = string.Empty;

    [StringLength(200)]
    public string? ItemText { get; set; }

    public int Sort { get; set; }

    public int Status { get; set; } = 1;

    [StringLength(500)]
    public string? Remark { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}

/// <summary>
/// 用户-角色关联实体
/// </summary>
public class UserRole
{
    public long UserId { get; set; }
    public long RoleId { get; set; }

    public virtual User User { get; set; } = null!;
    public virtual Role Role { get; set; } = null!;
}

/// <summary>
/// 角色-菜单关联实体
/// </summary>
public class RoleMenu
{
    public long RoleId { get; set; }
    public long MenuId { get; set; }

    public virtual Role Role { get; set; } = null!;
    public virtual Menu Menu { get; set; } = null!;
}
