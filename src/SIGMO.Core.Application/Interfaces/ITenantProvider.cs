namespace SIGMO.Core.Application.Interfaces;

/// <summary>
/// Resuelve la finca (tenant) de la petición actual.
/// </summary>
public interface ITenantProvider
{
    Guid FarmId { get; }
}
