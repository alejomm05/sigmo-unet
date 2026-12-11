using SIGMO.Core.Application.Interfaces;

namespace SIGMO.Presentation.API.Tenancy;

/// <summary>
/// Extrae el tenant (FarmId) exclusivamente del claim 'farm_id' del JWT.
/// Previene vulnerabilidades BOLA/IDOR (OWASP API1:2023).
/// </summary>
public sealed class HttpTenantProvider : ITenantProvider
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public HttpTenantProvider(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public Guid FarmId
    {
        get
        {
            var claim = _httpContextAccessor.HttpContext?.User.FindFirst("farm_id")?.Value;
            
            if (!Guid.TryParse(claim, out var farmId) || farmId == Guid.Empty)
            {
                throw new UnauthorizedAccessException("Token JWT inválido o sin claim 'farm_id'.");
            }

            return farmId;
        }
    }
}
