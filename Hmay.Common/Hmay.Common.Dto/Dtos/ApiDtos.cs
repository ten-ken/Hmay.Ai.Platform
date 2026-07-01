using Hmay.Common.Entity.Entities;

namespace Hmay.Common.Dto.Dtos;

/// <summary>
/// 统一返回结果
/// </summary>
public class ApiResult<T>
{
    public int Code { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    public static ApiResult<T> Success(T data, string message = "Success")
        => new() { Code = 200, Message = message, Data = data };

    public static ApiResult<T> Fail(string message, int code = 500)
        => new() { Code = code, Message = message, Data = default };
}

/// <summary>
/// 无数据返回结果
/// </summary>
public class ApiResult
{
    public int Code { get; set; }
    public string Message { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    public static ApiResult Success(string message = "Success")
        => new() { Code = 200, Message = message };

    public static ApiResult Fail(string message, int code = 500)
        => new() { Code = code, Message = message };
}

/// <summary>
/// 分页查询基础
/// </summary>
public class PageRequest
{
    private int _pageIndex = 1;
    private int _pageSize = 10;

    public int PageIndex
    {
        get => _pageIndex;
        set => _pageIndex = value < 1 ? 1 : value;
    }

    public int PageSize
    {
        get => _pageSize;
        set => _pageSize = value is < 1 or > 100 ? 10 : value;
    }

    public string? Keyword { get; set; }
}

/// <summary>
/// 分页返回结果
/// </summary>
public class PagedResult<T>
{
    public List<T> Items { get; set; } = new();
    public int Total { get; set; }
    public int PageIndex { get; set; }
    public int PageSize { get; set; }

    public int TotalPages => (int)Math.Ceiling(Total / (double)PageSize);
    public bool HasPrevious => PageIndex > 1;
    public bool HasNext => PageIndex < TotalPages;
}

// ============= Auth 相关 DTO =============

public class LoginRequestDto
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class LoginResponseDto
{
    public string Token { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public UserInfoDto User { get; set; } = new();
}

public class UserInfoDto
{
    public long Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string? Nickname { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Avatar { get; set; }
    public long? DepartmentId { get; set; }
    public string? DepartmentName { get; set; }
    public List<string> Roles { get; set; } = new();
    public List<string> Permissions { get; set; } = new();
}

public class UserCreateDto
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Nickname { get; set; }
    public long? DepartmentId { get; set; }
    public List<long> RoleIds { get; set; } = new();
}

public class UserUpdateDto
{
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Nickname { get; set; }
    public string? Avatar { get; set; }
    public long? DepartmentId { get; set; }
    public int? Status { get; set; }
    public List<long>? RoleIds { get; set; }
}

public class RoleDto
{
    public long Id { get; set; }
    public string RoleName { get; set; } = string.Empty;
    public string RoleCode { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int Status { get; set; }
    public List<long> MenuIds { get; set; } = new();
}

public class DepartmentDto
{
    public long Id { get; set; }
    public string DeptName { get; set; } = string.Empty;
    public string? DeptCode { get; set; }
    public long? ParentId { get; set; }
    public int Sort { get; set; }
    public string? Description { get; set; }
    public int Status { get; set; }
}

public class MenuDto
{
    public long Id { get; set; }
    public string MenuName { get; set; } = string.Empty;
    public string? Path { get; set; }
    public string? Component { get; set; }
    public string? Icon { get; set; }
    public int MenuType { get; set; }
    public string? Permission { get; set; }
    public long? ParentId { get; set; }
    public int Sort { get; set; }
    public int Status { get; set; }
    public List<MenuDto> Children { get; set; } = new();
}

public class DictionaryDto
{
    public long Id { get; set; }
    public string DictCode { get; set; } = string.Empty;
    public string DictName { get; set; } = string.Empty;
    public string ItemValue { get; set; } = string.Empty;
    public string? ItemText { get; set; }
    public int Sort { get; set; }
    public int Status { get; set; }
    public string? Remark { get; set; }
}

// ============= Order 相关 DTO =============

public class OrderCreateDto
{
    public string ReceiverName { get; set; } = string.Empty;
    public string ReceiverPhone { get; set; } = string.Empty;
    public string ReceiverAddress { get; set; } = string.Empty;
    public int PaymentMethod { get; set; }
    public string? Remark { get; set; }
    public List<OrderItemDto> Items { get; set; } = new();
}

public class OrderItemDto
{
    public long Id { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? ProductSku { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalPrice { get; set; }
    public string? ProductImage { get; set; }
}

public class OrderUpdateDto
{
    public int? Status { get; set; }
    public string? Remark { get; set; }
}

public class OrderDto
{
    public long Id { get; set; }
    public string OrderNo { get; set; } = string.Empty;
    public long UserId { get; set; }
    public string? Username { get; set; }
    public string ReceiverName { get; set; } = string.Empty;
    public string ReceiverPhone { get; set; } = string.Empty;
    public string ReceiverAddress { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public int Status { get; set; }
    public string StatusText { get; set; } = string.Empty;
    public int PaymentMethod { get; set; }
    public string? Remark { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? PaidAt { get; set; }
    public DateTime? ShippedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public List<OrderItemDto> Items { get; set; } = new();
}

// ============= AI Chat 相关 DTO =============

public class ChatRequestDto
{
    public string Message { get; set; } = string.Empty;
    public string? UserId { get; set; }
    public string? ConversationId { get; set; }
}

public class ChatResponseDto
{
    public string Reply { get; set; } = string.Empty;
    public string ConversationId { get; set; } = string.Empty;
    public string? Intent { get; set; }
    public List<string> ToolsCalled { get; set; } = new();
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}
