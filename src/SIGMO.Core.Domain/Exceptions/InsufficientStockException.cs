namespace SIGMO.Core.Domain.Exceptions;

/// <summary>
/// Se lanza cuando se intenta descontar más stock del disponible en un insumo.
/// </summary>
public sealed class InsufficientStockException : DomainException
{
    public InsufficientStockException(string supplyName, decimal requested, decimal available)
        : base(FormattableString.Invariant(
            $"Stock insuficiente de '{supplyName}'. Solicitado: {requested:0.##}, disponible: {available:0.##}."))
    {
        SupplyName = supplyName;
        Requested = requested;
        Available = available;
    }

    public string SupplyName { get; }

    public decimal Requested { get; }

    public decimal Available { get; }
}
