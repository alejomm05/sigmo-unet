namespace SIGMO.Core.Application.Interfaces;

/// <summary>
/// Servicio de generación de tokens JWT (HS256) con claims de usuario, rol y tenant.
/// </summary>
public interface IJwtTokenService
{
    string GenerateToken(Guid userId, string email, string role, Guid farmId);
}
