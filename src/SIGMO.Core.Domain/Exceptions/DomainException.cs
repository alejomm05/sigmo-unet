namespace SIGMO.Core.Domain.Exceptions;

/// <summary>
/// Excepción base para violaciones de reglas de negocio. Se traduce a HTTP 400.
/// </summary>
public class DomainException : Exception
{
    public DomainException(string message) : base(message)
    {
    }

    public DomainException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
