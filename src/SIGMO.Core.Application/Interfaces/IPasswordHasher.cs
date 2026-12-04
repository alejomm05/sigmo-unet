namespace SIGMO.Core.Application.Interfaces;

/// <summary>Servicio de hashing de contraseñas (implementado en infraestructura).</summary>
public interface IPasswordHasher
{
    string Hash(string password);

    bool Verify(string password, string hash);
}
