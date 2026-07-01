using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Hmay.Common.Const.Constants;
using Hmay.Common.Dto.Dtos;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using JwtConstants = Hmay.Common.Const.Constants.JwtConstants;

namespace Hmay.Auth.Service.Security;

/// <summary>
/// JWT Token 生成与验证服务
/// </summary>
public interface IJwtTokenService
{
    /// <summary>
    /// 生成 Access Token
    /// </summary>
    (string token, DateTime expiresAt) GenerateAccessToken(UserInfoDto user);

    /// <summary>
    /// 生成 Refresh Token
    /// </summary>
    string GenerateRefreshToken();

    /// <summary>
    /// 验证 Token
    /// </summary>
    ClaimsPrincipal? ValidateToken(string token);

    /// <summary>
    /// 从 ClaimsPrincipal 提取用户信息
    /// </summary>
    UserInfoDto? ExtractUserInfo(ClaimsPrincipal principal);
}

public class JwtTokenService : IJwtTokenService
{
    private readonly IConfiguration _configuration;
    private readonly byte[] _keyBytes;

    public JwtTokenService(IConfiguration configuration)
    {
        _configuration = configuration;
        var secretKey = _configuration["Jwt:SecretKey"]
            ?? throw new InvalidOperationException("JWT SecretKey 未配置");
        _keyBytes = Encoding.UTF8.GetBytes(secretKey);
    }

    public (string token, DateTime expiresAt) GenerateAccessToken(UserInfoDto user)
    {
        var expireMinutes = int.Parse(_configuration["Jwt:ExpireMinutes"] ?? "120");
        var expiresAt = DateTime.UtcNow.AddMinutes(expireMinutes);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString("N")),
            new(JwtConstants.ClaimUserId, user.Id.ToString()),
            new(JwtConstants.ClaimUsername, user.Username),
            new(JwtConstants.ClaimIssuer, JwtConstants.ClaimIssuer)
        };

        if (user.DepartmentId.HasValue)
        {
            claims.Add(new Claim(JwtConstants.ClaimDepartmentId, user.DepartmentId.Value.ToString()));
        }

        foreach (var role in user.Roles)
        {
            claims.Add(new Claim(JwtConstants.ClaimRoles, role));
            claims.Add(new Claim(ClaimTypes.Role, role));
        }

        foreach (var perm in user.Permissions)
        {
            claims.Add(new Claim(JwtConstants.ClaimPermissions, perm));
        }

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = expiresAt,
            Issuer = _configuration["Jwt:Issuer"] ?? JwtConstants.ClaimIssuer,
            Audience = _configuration["Jwt:Audience"] ?? JwtConstants.ClaimAudience,
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(_keyBytes),
                SecurityAlgorithms.HmacSha256Signature)
        };

        var tokenHandler = new JwtSecurityTokenHandler();
        var token = tokenHandler.CreateToken(tokenDescriptor);
        return (tokenHandler.WriteToken(token), expiresAt);
    }

    public string GenerateRefreshToken()
    {
        var randomBytes = new byte[32];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomBytes);
        return Convert.ToBase64String(randomBytes);
    }

    public ClaimsPrincipal? ValidateToken(string token)
    {
        try
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var validationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = _configuration["Jwt:Issuer"] ?? JwtConstants.ClaimIssuer,
                ValidAudience = _configuration["Jwt:Audience"] ?? JwtConstants.ClaimAudience,
                IssuerSigningKey = new SymmetricSecurityKey(_keyBytes),
                ClockSkew = TimeSpan.FromMinutes(1)
            };

            var principal = tokenHandler.ValidateToken(token, validationParameters, out _);
            return principal;
        }
        catch
        {
            return null;
        }
    }

    public UserInfoDto? ExtractUserInfo(ClaimsPrincipal principal)
    {
        if (principal == null) return null;

        var userIdStr = principal.FindFirst(JwtConstants.ClaimUserId)?.Value;
        if (string.IsNullOrEmpty(userIdStr) || !long.TryParse(userIdStr, out var userId))
            return null;

        var username = principal.FindFirst(JwtConstants.ClaimUsername)?.Value ?? string.Empty;
        var deptStr = principal.FindFirst(JwtConstants.ClaimDepartmentId)?.Value;
        long? deptId = long.TryParse(deptStr, out var d) ? d : null;

        var roles = principal.FindAll(JwtConstants.ClaimRoles).Select(c => c.Value).ToList();
        var perms = principal.FindAll(JwtConstants.ClaimPermissions).Select(c => c.Value).ToList();

        return new UserInfoDto
        {
            Id = userId,
            Username = username,
            DepartmentId = deptId,
            Roles = roles,
            Permissions = perms
        };
    }
}
