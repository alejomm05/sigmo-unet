using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using SIGMO.Core.Application.Interfaces;

namespace SIGMO.Infrastructure.Persistence.Services;

/// <summary>
/// Genera tokens JWT firmados con HMAC-SHA256.
/// Claims: sub (userId), email, role, farm_id, jti.
/// </summary>
public class JwtTokenService : IJwtTokenService
{
    private readonly IConfiguration _config;

    public JwtTokenService(IConfiguration config)
    {
        _config = config;
    }

    public string GenerateToken(Guid userId, string email, string role, Guid farmId)
    {
        var secret = _config["Jwt:Secret"] 
            ?? throw new InvalidOperationException("Jwt:Secret no está configurado");
        
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
            new Claim(ClaimTypes.Email, email),
            new Claim(ClaimTypes.Role, role),
            new Claim("farm_id", farmId.ToString()),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"] ?? "sigmo-unet",
            audience: _config["Jwt:Audience"] ?? "sigmo-unet-clients",
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(
                double.TryParse(_config["Jwt:ExpirationMinutes"], out var mins) ? mins : 60),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
