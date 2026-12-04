namespace SIGMO.Core.Domain.Entities;

/// <summary>
/// Contrato de aislamiento multi-finca. Toda entidad de negocio debe pertenecer a una finca.
/// </summary>
public interface ITenantEntity
{
    Guid FarmId { get; set; }
}
