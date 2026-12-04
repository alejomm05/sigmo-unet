using SIGMO.Core.Application.Interfaces;

namespace SIGMO.Presentation.API.Tenancy;

/// <summary>
/// Resuelve el tenant desde el header "X-Farm-Id" o, si no viene,
/// desde la finca por defecto configurada (útil en desarrollo).
/// </summary>
public sealed class HttpTenantProvider : ITenantProvider
{
    public const string HeaderName = "X-Farm-Id";

    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly Guid _defaultFarmId;

    public HttpTenantProvider(IHttpContextAccessor httpContextAccessor, IConfiguration configuration)
    {
        _httpContextAccessor = httpContextAccessor;
        _defaultFarmId = configuration.GetValue<Guid?>("Tenant:DefaultFarmId") ?? Guid.Empty;
    }

    public Guid FarmId
    {
        get
        {
            var headerValue = _httpContextAccessor.HttpContext?.Request.Headers[HeaderName].FirstOrDefault();

            if (Guid.TryParse(headerValue, out var farmId) && farmId != Guid.Empty)
            {
                return farmId;
            }

            return _defaultFarmId;
        }
    }
}
