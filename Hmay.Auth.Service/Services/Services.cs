using Hmay.Auth.Service.Repository;
using Hmay.Auth.Service.Security;
using Hmay.Common.Dto.Dtos;
using Hmay.Common.Exception.Exceptions;
using Hmay.Common.Helper.Helpers;
using Hmay.Common.Entity.Entities;

namespace Hmay.Auth.Service.Services;

public interface IAuthService
{
    Task<LoginResponseDto> LoginAsync(LoginRequestDto request);
    Task<UserInfoDto> GetUserInfoAsync(long userId);
    Task<List<MenuDto>> GetUserMenusAsync(long userId);
    Task<List<string>> GetUserPermissionsAsync(long userId);
}

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepo;
    private readonly IMenuRepository _menuRepo;
    private readonly IRoleRepository _roleRepo;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        IUserRepository userRepo,
        IMenuRepository menuRepo,
        IRoleRepository roleRepo,
        IJwtTokenService jwtTokenService,
        ILogger<AuthService> logger)
    {
        _userRepo = userRepo;
        _menuRepo = menuRepo;
        _roleRepo = roleRepo;
        _jwtTokenService = jwtTokenService;
        _logger = logger;
    }

    public async Task<LoginResponseDto> LoginAsync(LoginRequestDto request)
    {
        _logger.LogInformation("用户登录请求: {Username}", request.Username);

        var user = await _userRepo.GetByUsernameAsync(request.Username);
        if (user == null)
        {
            throw new UnauthorizedException("用户名或密码错误");
        }

        if (user.Status != 1)
        {
            throw new ForbiddenException("账号已被禁用");
        }

        if (!PasswordHelper.VerifyPassword(request.Password, user.PasswordHash))
        {
            throw new UnauthorizedException("用户名或密码错误");
        }

        var userInfo = await BuildUserInfoAsync(user);
        var (token, expiresAt) = _jwtTokenService.GenerateAccessToken(userInfo);
        var refreshToken = _jwtTokenService.GenerateRefreshToken();

        _logger.LogInformation("用户 {Username} 登录成功", user.Username);

        return new LoginResponseDto
        {
            Token = token,
            RefreshToken = refreshToken,
            ExpiresAt = expiresAt,
            User = userInfo
        };
    }

    public async Task<UserInfoDto> GetUserInfoAsync(long userId)
    {
        var user = await _userRepo.GetWithDetailsAsync(userId)
            ?? throw new NotFoundException("用户不存在");

        return await BuildUserInfoAsync(user);
    }

    public async Task<List<MenuDto>> GetUserMenusAsync(long userId)
    {
        var menus = await _menuRepo.GetUserMenusAsync(userId);
        return BuildMenuTree(menus, null);
    }

    public async Task<List<string>> GetUserPermissionsAsync(long userId)
    {
        return await _menuRepo.GetUserPermissionsAsync(userId);
    }

    private async Task<UserInfoDto> BuildUserInfoAsync(User user)
    {
        var roles = await _userRepo.GetUserRolesAsync(user.Id);
        var permissions = await _menuRepo.GetUserPermissionsAsync(user.Id);

        return new UserInfoDto
        {
            Id = user.Id,
            Username = user.Username,
            Nickname = user.Nickname,
            Email = user.Email,
            Phone = user.Phone,
            Avatar = user.Avatar,
            DepartmentId = user.DepartmentId,
            DepartmentName = user.Department?.DeptName,
            Roles = roles.Select(r => r.RoleCode).ToList(),
            Permissions = permissions
        };
    }

    private static List<MenuDto> BuildMenuTree(List<Menu> menus, long? parentId)
    {
        return menus
            .Where(m => m.ParentId == parentId)
            .Select(m => new MenuDto
            {
                Id = m.Id,
                MenuName = m.MenuName,
                Path = m.Path,
                Component = m.Component,
                Icon = m.Icon,
                MenuType = m.MenuType,
                Permission = m.Permission,
                ParentId = m.ParentId,
                Sort = m.Sort,
                Status = m.Status,
                Children = BuildMenuTree(menus, m.Id)
            })
            .OrderBy(m => m.Sort)
            .ToList();
    }
}

public interface IUserService
{
    Task<PagedResult<UserInfoDto>> GetPagedAsync(PageRequest request);
    Task<UserInfoDto> GetByIdAsync(long id);
    Task<long> CreateAsync(UserCreateDto dto);
    Task UpdateAsync(long id, UserUpdateDto dto);
    Task DeleteAsync(long id);
}

public class UserService : IUserService
{
    private readonly IUserRepository _userRepo;
    private readonly ILogger<UserService> _logger;

    public UserService(IUserRepository userRepo, ILogger<UserService> logger)
    {
        _userRepo = userRepo;
        _logger = logger;
    }

    public async Task<PagedResult<UserInfoDto>> GetPagedAsync(PageRequest request)
    {
        var (items, total) = await _userRepo.GetPagedAsync(request.PageIndex, request.PageSize, request.Keyword);

        var dtos = items.Select(u => new UserInfoDto
        {
            Id = u.Id,
            Username = u.Username,
            Nickname = u.Nickname,
            Email = u.Email,
            Phone = u.Phone,
            Avatar = u.Avatar,
            DepartmentId = u.DepartmentId,
            DepartmentName = u.Department?.DeptName
        }).ToList();

        return new PagedResult<UserInfoDto>
        {
            Items = dtos,
            Total = total,
            PageIndex = request.PageIndex,
            PageSize = request.PageSize
        };
    }

    public async Task<UserInfoDto> GetByIdAsync(long id)
    {
        var user = await _userRepo.GetWithDetailsAsync(id)
            ?? throw new NotFoundException($"用户 {id} 不存在");

        var roles = await _userRepo.GetUserRolesAsync(id);

        return new UserInfoDto
        {
            Id = user.Id,
            Username = user.Username,
            Nickname = user.Nickname,
            Email = user.Email,
            Phone = user.Phone,
            Avatar = user.Avatar,
            DepartmentId = user.DepartmentId,
            DepartmentName = user.Department?.DeptName,
            Roles = roles.Select(r => r.RoleCode).ToList()
        };
    }

    public async Task<long> CreateAsync(UserCreateDto dto)
    {
        var existing = await _userRepo.GetByUsernameAsync(dto.Username);
        if (existing != null)
        {
            throw new BusinessException("用户名已存在");
        }

        var user = new User
        {
            Username = dto.Username,
            PasswordHash = PasswordHelper.HashPassword(dto.Password),
            Email = dto.Email,
            Phone = dto.Phone,
            Nickname = dto.Nickname,
            DepartmentId = dto.DepartmentId,
            Status = 1
        };

        var userId = await _userRepo.AddAsync(user);

        if (dto.RoleIds.Any())
        {
            await _userRepo.AssignRolesAsync(userId, dto.RoleIds);
        }

        _logger.LogInformation("创建用户成功: {Username} (ID: {UserId})", dto.Username, userId);
        return userId;
    }

    public async Task UpdateAsync(long id, UserUpdateDto dto)
    {
        var user = await _userRepo.GetByIdAsync(id)
            ?? throw new NotFoundException($"用户 {id} 不存在");

        if (dto.Email != null) user.Email = dto.Email;
        if (dto.Phone != null) user.Phone = dto.Phone;
        if (dto.Nickname != null) user.Nickname = dto.Nickname;
        if (dto.Avatar != null) user.Avatar = dto.Avatar;
        if (dto.DepartmentId.HasValue) user.DepartmentId = dto.DepartmentId;
        if (dto.Status.HasValue) user.Status = dto.Status.Value;

        await _userRepo.UpdateAsync(user);

        if (dto.RoleIds != null)
        {
            await _userRepo.AssignRolesAsync(id, dto.RoleIds);
        }

        _logger.LogInformation("更新用户成功: ID {UserId}", id);
    }

    public async Task DeleteAsync(long id)
    {
        await _userRepo.DeleteAsync(id);
        _logger.LogInformation("禁用用户: ID {UserId}", id);
    }
}

public interface IRoleService
{
    Task<List<RoleDto>> GetAllAsync();
    Task<RoleDto> GetByIdAsync(long id);
    Task<long> CreateAsync(RoleDto dto);
    Task UpdateAsync(long id, RoleDto dto);
    Task DeleteAsync(long id);
}

public class RoleService : IRoleService
{
    private readonly IRoleRepository _roleRepo;
    public RoleService(IRoleRepository roleRepo) => _roleRepo = roleRepo;

    public async Task<List<RoleDto>> GetAllAsync()
    {
        var roles = await _roleRepo.GetAllAsync();
        return roles.Select(r => new RoleDto
        {
            Id = r.Id,
            RoleName = r.RoleName,
            RoleCode = r.RoleCode,
            Description = r.Description,
            Status = r.Status
        }).ToList();
    }

    public async Task<RoleDto> GetByIdAsync(long id)
    {
        var role = await _roleRepo.GetByIdAsync(id) ?? throw new NotFoundException("角色不存在");
        var menus = await _roleRepo.GetRoleMenusAsync(id);
        return new RoleDto
        {
            Id = role.Id,
            RoleName = role.RoleName,
            RoleCode = role.RoleCode,
            Description = role.Description,
            Status = role.Status,
            MenuIds = menus.Select(m => m.Id).ToList()
        };
    }

    public async Task<long> CreateAsync(RoleDto dto)
    {
        var role = new Role
        {
            RoleName = dto.RoleName,
            RoleCode = dto.RoleCode,
            Description = dto.Description,
            Status = 1
        };
        var id = await _roleRepo.AddAsync(role);
        if (dto.MenuIds.Any()) await _roleRepo.AssignMenusAsync(id, dto.MenuIds);
        return id;
    }

    public async Task UpdateAsync(long id, RoleDto dto)
    {
        var role = await _roleRepo.GetByIdAsync(id) ?? throw new NotFoundException("角色不存在");
        role.RoleName = dto.RoleName;
        role.RoleCode = dto.RoleCode;
        role.Description = dto.Description;
        if (dto.Status > 0) role.Status = dto.Status;
        await _roleRepo.UpdateAsync(role);
        if (dto.MenuIds != null) await _roleRepo.AssignMenusAsync(id, dto.MenuIds);
    }

    public async Task DeleteAsync(long id) => await _roleRepo.DeleteAsync(id);
}

public interface IDepartmentService
{
    Task<List<DepartmentDto>> GetAllAsync();
    Task<DepartmentDto> GetByIdAsync(long id);
    Task<long> CreateAsync(DepartmentDto dto);
    Task UpdateAsync(long id, DepartmentDto dto);
    Task DeleteAsync(long id);
}

public class DepartmentService : IDepartmentService
{
    private readonly IDepartmentRepository _repo;
    public DepartmentService(IDepartmentRepository repo) => _repo = repo;

    public async Task<List<DepartmentDto>> GetAllAsync()
    {
        var list = await _repo.GetAllAsync();
        return list.Select(d => new DepartmentDto
        {
            Id = d.Id, DeptName = d.DeptName, DeptCode = d.DeptCode,
            ParentId = d.ParentId, Sort = d.Sort, Description = d.Description, Status = d.Status
        }).ToList();
    }

    public async Task<DepartmentDto> GetByIdAsync(long id)
    {
        var d = await _repo.GetByIdAsync(id) ?? throw new NotFoundException("部门不存在");
        return new DepartmentDto
        {
            Id = d.Id, DeptName = d.DeptName, DeptCode = d.DeptCode,
            ParentId = d.ParentId, Sort = d.Sort, Description = d.Description, Status = d.Status
        };
    }

    public async Task<long> CreateAsync(DepartmentDto dto)
    {
        var dept = new Department
        {
            DeptName = dto.DeptName, DeptCode = dto.DeptCode, ParentId = dto.ParentId,
            Sort = dto.Sort, Description = dto.Description, Status = 1
        };
        return await _repo.AddAsync(dept);
    }

    public async Task UpdateAsync(long id, DepartmentDto dto)
    {
        var dept = await _repo.GetByIdAsync(id) ?? throw new NotFoundException("部门不存在");
        dept.DeptName = dto.DeptName; dept.DeptCode = dto.DeptCode;
        dept.ParentId = dto.ParentId; dept.Sort = dto.Sort;
        dept.Description = dto.Description;
        if (dto.Status > 0) dept.Status = dto.Status;
        await _repo.UpdateAsync(dept);
    }

    public async Task DeleteAsync(long id) => await _repo.DeleteAsync(id);
}

public interface IMenuService
{
    Task<List<MenuDto>> GetMenuTreeAsync();
    Task<MenuDto> GetByIdAsync(long id);
    Task<long> CreateAsync(MenuDto dto);
    Task UpdateAsync(long id, MenuDto dto);
    Task DeleteAsync(long id);
}

public class MenuService : IMenuService
{
    private readonly IMenuRepository _repo;
    public MenuService(IMenuRepository repo) => _repo = repo;

    public async Task<List<MenuDto>> GetMenuTreeAsync()
    {
        var menus = await _repo.GetAllAsync();
        return BuildTree(menus, null);
    }

    public async Task<MenuDto> GetByIdAsync(long id)
    {
        var m = await _repo.GetByIdAsync(id) ?? throw new NotFoundException("菜单不存在");
        return new MenuDto
        {
            Id = m.Id, MenuName = m.MenuName, Path = m.Path, Component = m.Component,
            Icon = m.Icon, MenuType = m.MenuType, Permission = m.Permission,
            ParentId = m.ParentId, Sort = m.Sort, Status = m.Status
        };
    }

    public async Task<long> CreateAsync(MenuDto dto)
    {
        var menu = new Menu
        {
            MenuName = dto.MenuName, Path = dto.Path, Component = dto.Component,
            Icon = dto.Icon, MenuType = dto.MenuType, Permission = dto.Permission,
            ParentId = dto.ParentId, Sort = dto.Sort, Status = 1
        };
        return await _repo.AddAsync(menu);
    }

    public async Task UpdateAsync(long id, MenuDto dto)
    {
        var menu = await _repo.GetByIdAsync(id) ?? throw new NotFoundException("菜单不存在");
        menu.MenuName = dto.MenuName; menu.Path = dto.Path; menu.Component = dto.Component;
        menu.Icon = dto.Icon; menu.MenuType = dto.MenuType; menu.Permission = dto.Permission;
        menu.ParentId = dto.ParentId; menu.Sort = dto.Sort;
        if (dto.Status > 0) menu.Status = dto.Status;
        await _repo.UpdateAsync(menu);
    }

    public async Task DeleteAsync(long id) => await _repo.DeleteAsync(id);

    private static List<MenuDto> BuildTree(List<Menu> menus, long? parentId)
    {
        return menus.Where(m => m.ParentId == parentId).Select(m => new MenuDto
        {
            Id = m.Id, MenuName = m.MenuName, Path = m.Path, Component = m.Component,
            Icon = m.Icon, MenuType = m.MenuType, Permission = m.Permission,
            ParentId = m.ParentId, Sort = m.Sort, Status = m.Status,
            Children = BuildTree(menus, m.Id)
        }).OrderBy(m => m.Sort).ToList();
    }
}

public interface IDictionaryService
{
    Task<List<DictionaryDto>> GetAllAsync();
    Task<List<DictionaryDto>> GetByCodeAsync(string code);
    Task<long> CreateAsync(DictionaryDto dto);
    Task UpdateAsync(long id, DictionaryDto dto);
    Task DeleteAsync(long id);
}

public class DictionaryService : IDictionaryService
{
    private readonly IDictionaryRepository _repo;
    public DictionaryService(IDictionaryRepository repo) => _repo = repo;

    public async Task<List<DictionaryDto>> GetAllAsync()
    {
        var list = await _repo.GetAllAsync();
        return list.Select(d => new DictionaryDto
        {
            Id = d.Id, DictCode = d.DictCode, DictName = d.DictName,
            ItemValue = d.ItemValue, ItemText = d.ItemText, Sort = d.Sort,
            Status = d.Status, Remark = d.Remark
        }).ToList();
    }

    public async Task<List<DictionaryDto>> GetByCodeAsync(string code)
    {
        var list = await _repo.GetByCodeAsync(code);
        return list.Select(d => new DictionaryDto
        {
            Id = d.Id, DictCode = d.DictCode, DictName = d.DictName,
            ItemValue = d.ItemValue, ItemText = d.ItemText, Sort = d.Sort,
            Status = d.Status, Remark = d.Remark
        }).ToList();
    }

    public async Task<long> CreateAsync(DictionaryDto dto)
    {
        var dict = new Dictionary
        {
            DictCode = dto.DictCode, DictName = dto.DictName, ItemValue = dto.ItemValue,
            ItemText = dto.ItemText, Sort = dto.Sort, Remark = dto.Remark, Status = 1
        };
        return await _repo.AddAsync(dict);
    }

    public async Task UpdateAsync(long id, DictionaryDto dto)
    {
        var dict = await _repo.GetByIdAsync(id) ?? throw new NotFoundException("字典项不存在");
        dict.DictCode = dto.DictCode; dict.DictName = dto.DictName;
        dict.ItemValue = dto.ItemValue; dict.ItemText = dto.ItemText;
        dict.Sort = dto.Sort; dict.Remark = dto.Remark;
        if (dto.Status > 0) dict.Status = dto.Status;
        await _repo.UpdateAsync(dict);
    }

    public async Task DeleteAsync(long id) => await _repo.DeleteAsync(id);
}
