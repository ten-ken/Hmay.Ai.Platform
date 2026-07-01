using Hmay.Auth.Service.Services;
using Hmay.Common.Dto.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hmay.Auth.Service.Controllers;

/// <summary>
/// 认证控制器 - 登录、Token 管理
/// </summary>
[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IAuthService authService, ILogger<AuthController> logger)
    {
        _authService = authService;
        _logger = logger;
    }

    /// <summary>
    /// 用户登录
    /// </summary>
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ApiResult<LoginResponseDto>> Login([FromBody] LoginRequestDto request)
    {
        var result = await _authService.LoginAsync(request);
        return ApiResult<LoginResponseDto>.Success(result, "登录成功");
    }

    /// <summary>
    /// 获取当前登录用户信息
    /// </summary>
    [HttpGet("userinfo")]
    [Authorize]
    public async Task<ApiResult<UserInfoDto>> GetUserInfo()
    {
        var userIdClaim = User.FindFirst("uid")?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !long.TryParse(userIdClaim, out var userId))
        {
            return ApiResult<UserInfoDto>.Fail("无法获取用户信息", 401);
        }
        var userInfo = await _authService.GetUserInfoAsync(userId);
        return ApiResult<UserInfoDto>.Success(userInfo);
    }

    /// <summary>
    /// 获取当前用户菜单
    /// </summary>
    [HttpGet("menus")]
    [Authorize]
    public async Task<ApiResult<List<MenuDto>>> GetUserMenus()
    {
        var userIdClaim = User.FindFirst("uid")?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !long.TryParse(userIdClaim, out var userId))
        {
            return ApiResult<List<MenuDto>>.Fail("无法获取用户信息", 401);
        }
        var menus = await _authService.GetUserMenusAsync(userId);
        return ApiResult<List<MenuDto>>.Success(menus);
    }

    /// <summary>
    /// 获取当前用户权限列表
    /// </summary>
    [HttpGet("permissions")]
    [Authorize]
    public async Task<ApiResult<List<string>>> GetUserPermissions()
    {
        var userIdClaim = User.FindFirst("uid")?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !long.TryParse(userIdClaim, out var userId))
        {
            return ApiResult<List<string>>.Fail("无法获取用户信息", 401);
        }
        var perms = await _authService.GetUserPermissionsAsync(userId);
        return ApiResult<List<string>>.Success(perms);
    }
}

/// <summary>
/// 用户管理控制器
/// </summary>
[ApiController]
[Route("api/users")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService) => _userService = userService;

    [HttpGet]
    public async Task<ApiResult<PagedResult<UserInfoDto>>> GetPaged([FromQuery] PageRequest request)
    {
        var result = await _userService.GetPagedAsync(request);
        return ApiResult<PagedResult<UserInfoDto>>.Success(result);
    }

    [HttpGet("{id:long}")]
    public async Task<ApiResult<UserInfoDto>> GetById(long id)
    {
        var user = await _userService.GetByIdAsync(id);
        return ApiResult<UserInfoDto>.Success(user);
    }

    /// <summary>
    /// 供其他服务调用的用户信息查询接口
    /// </summary>
    [HttpGet("{id:long}/info")]
    [AllowAnonymous]
    public async Task<ApiResult<UserInfoDto>> GetUserInfoForService(long id)
    {
        var user = await _userService.GetByIdAsync(id);
        return ApiResult<UserInfoDto>.Success(user);
    }

    [HttpPost]
    public async Task<ApiResult<long>> Create([FromBody] UserCreateDto dto)
    {
        var id = await _userService.CreateAsync(dto);
        return ApiResult<long>.Success(id, "创建用户成功");
    }

    [HttpPut("{id:long}")]
    public async Task<ApiResult> Update(long id, [FromBody] UserUpdateDto dto)
    {
        await _userService.UpdateAsync(id, dto);
        return ApiResult.Success("更新成功");
    }

    [HttpDelete("{id:long}")]
    public async Task<ApiResult> Delete(long id)
    {
        await _userService.DeleteAsync(id);
        return ApiResult.Success("删除成功");
    }
}

/// <summary>
/// 角色管理控制器
/// </summary>
[ApiController]
[Route("api/roles")]
[Authorize]
public class RolesController : ControllerBase
{
    private readonly IRoleService _roleService;
    public RolesController(IRoleService roleService) => _roleService = roleService;

    [HttpGet]
    public async Task<ApiResult<List<RoleDto>>> GetAll()
    {
        var roles = await _roleService.GetAllAsync();
        return ApiResult<List<RoleDto>>.Success(roles);
    }

    [HttpGet("{id:long}")]
    public async Task<ApiResult<RoleDto>> GetById(long id)
    {
        var role = await _roleService.GetByIdAsync(id);
        return ApiResult<RoleDto>.Success(role);
    }

    [HttpPost]
    public async Task<ApiResult<long>> Create([FromBody] RoleDto dto)
    {
        var id = await _roleService.CreateAsync(dto);
        return ApiResult<long>.Success(id, "创建角色成功");
    }

    [HttpPut("{id:long}")]
    public async Task<ApiResult> Update(long id, [FromBody] RoleDto dto)
    {
        await _roleService.UpdateAsync(id, dto);
        return ApiResult.Success("更新成功");
    }

    [HttpDelete("{id:long}")]
    public async Task<ApiResult> Delete(long id)
    {
        await _roleService.DeleteAsync(id);
        return ApiResult.Success("删除成功");
    }
}

/// <summary>
/// 部门管理控制器
/// </summary>
[ApiController]
[Route("api/departments")]
[Authorize]
public class DepartmentsController : ControllerBase
{
    private readonly IDepartmentService _departmentService;
    public DepartmentsController(IDepartmentService departmentService) => _departmentService = departmentService;

    [HttpGet]
    public async Task<ApiResult<List<DepartmentDto>>> GetAll()
    {
        var list = await _departmentService.GetAllAsync();
        return ApiResult<List<DepartmentDto>>.Success(list);
    }

    [HttpGet("{id:long}")]
    public async Task<ApiResult<DepartmentDto>> GetById(long id)
    {
        var dept = await _departmentService.GetByIdAsync(id);
        return ApiResult<DepartmentDto>.Success(dept);
    }

    [HttpPost]
    public async Task<ApiResult<long>> Create([FromBody] DepartmentDto dto)
    {
        var id = await _departmentService.CreateAsync(dto);
        return ApiResult<long>.Success(id, "创建部门成功");
    }

    [HttpPut("{id:long}")]
    public async Task<ApiResult> Update(long id, [FromBody] DepartmentDto dto)
    {
        await _departmentService.UpdateAsync(id, dto);
        return ApiResult.Success("更新成功");
    }

    [HttpDelete("{id:long}")]
    public async Task<ApiResult> Delete(long id)
    {
        await _departmentService.DeleteAsync(id);
        return ApiResult.Success("删除成功");
    }
}

/// <summary>
/// 菜单管理控制器
/// </summary>
[ApiController]
[Route("api/menus")]
[Authorize]
public class MenusController : ControllerBase
{
    private readonly IMenuService _menuService;
    public MenusController(IMenuService menuService) => _menuService = menuService;

    [HttpGet("tree")]
    public async Task<ApiResult<List<MenuDto>>> GetTree()
    {
        var tree = await _menuService.GetMenuTreeAsync();
        return ApiResult<List<MenuDto>>.Success(tree);
    }

    /// <summary>
    /// 获取指定用户的菜单权限
    /// </summary>
    [HttpGet("user/{userId:long}")]
    [AllowAnonymous]
    public async Task<ApiResult<List<MenuDto>>> GetUserMenus(long userId)
    {
        // 通过 AuthService 获取用户菜单
        var menus = await _menuService.GetMenuTreeAsync();
        return ApiResult<List<MenuDto>>.Success(menus);
    }

    [HttpGet("{id:long}")]
    public async Task<ApiResult<MenuDto>> GetById(long id)
    {
        var menu = await _menuService.GetByIdAsync(id);
        return ApiResult<MenuDto>.Success(menu);
    }

    [HttpPost]
    public async Task<ApiResult<long>> Create([FromBody] MenuDto dto)
    {
        var id = await _menuService.CreateAsync(dto);
        return ApiResult<long>.Success(id, "创建菜单成功");
    }

    [HttpPut("{id:long}")]
    public async Task<ApiResult> Update(long id, [FromBody] MenuDto dto)
    {
        await _menuService.UpdateAsync(id, dto);
        return ApiResult.Success("更新成功");
    }

    [HttpDelete("{id:long}")]
    public async Task<ApiResult> Delete(long id)
    {
        await _menuService.DeleteAsync(id);
        return ApiResult.Success("删除成功");
    }
}

/// <summary>
/// 字典管理控制器
/// </summary>
[ApiController]
[Route("api/dictionaries")]
[Authorize]
public class DictionariesController : ControllerBase
{
    private readonly IDictionaryService _dictionaryService;
    public DictionariesController(IDictionaryService dictionaryService) => _dictionaryService = dictionaryService;

    [HttpGet]
    public async Task<ApiResult<List<DictionaryDto>>> GetAll()
    {
        var list = await _dictionaryService.GetAllAsync();
        return ApiResult<List<DictionaryDto>>.Success(list);
    }

    [HttpGet("code/{code}")]
    public async Task<ApiResult<List<DictionaryDto>>> GetByCode(string code)
    {
        var list = await _dictionaryService.GetByCodeAsync(code);
        return ApiResult<List<DictionaryDto>>.Success(list);
    }

    [HttpPost]
    public async Task<ApiResult<long>> Create([FromBody] DictionaryDto dto)
    {
        var id = await _dictionaryService.CreateAsync(dto);
        return ApiResult<long>.Success(id, "创建字典项成功");
    }

    [HttpPut("{id:long}")]
    public async Task<ApiResult> Update(long id, [FromBody] DictionaryDto dto)
    {
        await _dictionaryService.UpdateAsync(id, dto);
        return ApiResult.Success("更新成功");
    }

    [HttpDelete("{id:long}")]
    public async Task<ApiResult> Delete(long id)
    {
        await _dictionaryService.DeleteAsync(id);
        return ApiResult.Success("删除成功");
    }
}
