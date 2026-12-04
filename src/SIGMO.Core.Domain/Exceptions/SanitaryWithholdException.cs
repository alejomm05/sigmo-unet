namespace SIGMO.Core.Domain.Exceptions;

/// <summary>
/// Se lanza cuando se intenta ordeñar una vaca en periodo de retiro por antibióticos.
/// </summary>
public sealed class SanitaryWithholdException : DomainException
{
    public SanitaryWithholdException(string earTag)
        : base($"La vaca con arete '{earTag}' está en periodo de retiro por antibióticos (IsMilkWithheld = true). No se puede mezclar su leche al tanque.")
    {
        EarTag = earTag;
    }

    public string EarTag { get; }
}
