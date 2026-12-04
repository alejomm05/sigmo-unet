using SIGMO.Core.Domain.Exceptions;

namespace SIGMO.Core.Domain.Entities;

/// <summary>Vaca del rebaño. Contiene la regla de retiro sanitario de leche.</summary>
public class Cow : BaseEntity
{
    public const int MaxEarTagLength = 50;
    public const int MaxNameLength = 100;

    public string EarTag { get; private set; } = string.Empty;

    public string Name { get; private set; } = string.Empty;

    public DateTime? BirthDate { get; private set; }

    public Guid? BatchId { get; private set; }

    public Guid? PaddockId { get; private set; }

    /// <summary>Si es true, su leche no puede mezclarse al tanque.</summary>
    public bool IsMilkWithheld { get; private set; }

    public DateTime? WithholdingUntil { get; private set; }

    public bool IsActive { get; private set; } = true;

    public Batch? Batch { get; private set; }

    public Paddock? Paddock { get; private set; }

    private Cow()
    {
    }

    public static Cow Create(
        string earTag,
        string name,
        DateTime? birthDate = null,
        Guid? batchId = null,
        Guid? paddockId = null)
    {
        var cow = new Cow();
        cow.Update(earTag, name, birthDate, batchId, paddockId);
        return cow;
    }

    public void Update(string earTag, string name, DateTime? birthDate, Guid? batchId, Guid? paddockId)
    {
        var normalizedEarTag = (earTag ?? string.Empty).Trim().ToUpperInvariant();

        if (normalizedEarTag.Length == 0)
        {
            throw new DomainException("El arete de la vaca es obligatorio.");
        }

        if (normalizedEarTag.Length > MaxEarTagLength)
        {
            throw new DomainException($"El arete no puede superar {MaxEarTagLength} caracteres.");
        }

        var normalizedName = (name ?? string.Empty).Trim();

        if (normalizedName.Length == 0)
        {
            throw new DomainException("El nombre de la vaca es obligatorio.");
        }

        if (normalizedName.Length > MaxNameLength)
        {
            throw new DomainException($"El nombre de la vaca no puede superar {MaxNameLength} caracteres.");
        }

        if (birthDate.HasValue && birthDate.Value.Date > DateTime.UtcNow.Date)
        {
            throw new DomainException("La fecha de nacimiento no puede estar en el futuro.");
        }

        EarTag = normalizedEarTag;
        Name = normalizedName;
        BirthDate = birthDate;
        BatchId = batchId;
        PaddockId = paddockId;
    }

    /// <summary>Activa el retiro sanitario de leche hasta la fecha indicada.</summary>
    public void StartMilkWithholding(DateTime until)
    {
        if (until <= DateTime.UtcNow)
        {
            throw new DomainException("La fecha de retiro sanitario debe estar en el futuro.");
        }

        IsMilkWithheld = true;
        WithholdingUntil = until;
    }

    public void EndMilkWithholding()
    {
        IsMilkWithheld = false;
        WithholdingUntil = null;
    }

    public void Activate() => IsActive = true;

    public void Deactivate() => IsActive = false;
}
