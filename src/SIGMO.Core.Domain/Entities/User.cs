using SIGMO.Core.Domain.Enums;
using SIGMO.Core.Domain.Exceptions;

namespace SIGMO.Core.Domain.Entities;

/// <summary>Usuario operativo de una finca.</summary>
public class User : BaseEntity
{
    public const int MaxNameLength = 100;
    public const int MaxEmailLength = 256;
    public const int MaxUsernameLength = 100;

    public string FirstName { get; private set; } = string.Empty;

    public string LastName { get; private set; } = string.Empty;

    public string Username { get; private set; } = string.Empty;

    public string Email { get; private set; } = string.Empty;

    public string PasswordHash { get; private set; } = string.Empty;

    public UserRole Role { get; private set; } = UserRole.Milker;

    public bool IsActive { get; private set; } = true;

    public string FullName => $"{FirstName} {LastName}".Trim();

    private User()
    {
    }

    public static User Create(
        string firstName,
        string lastName,
        string email,
        string passwordHash,
        UserRole role = UserRole.Milker,
        string? username = null)
    {
        var user = new User();
        user.UpdateProfile(firstName, lastName, email, role, username ?? email);
        user.SetPasswordHash(passwordHash);
        return user;
    }

    public void UpdateProfile(
        string firstName,
        string lastName,
        string email,
        UserRole role,
        string? username = null)
    {
        FirstName = NormalizeName(firstName, nameof(FirstName));
        LastName = NormalizeName(lastName, nameof(LastName));
        Email = NormalizeEmail(email);
        Username = NormalizeUsername(username ?? Email);
        Role = role;
    }

    public void SetPasswordHash(string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
        {
            throw new DomainException("El hash de contraseña es obligatorio.");
        }

        PasswordHash = passwordHash;
    }

    public void Activate() => IsActive = true;

    public void Deactivate() => IsActive = false;

    private static string NormalizeName(string value, string fieldName)
    {
        var normalized = (value ?? string.Empty).Trim();

        if (normalized.Length == 0)
        {
            throw new DomainException($"El campo {fieldName} es obligatorio.");
        }

        if (normalized.Length > MaxNameLength)
        {
            throw new DomainException($"El campo {fieldName} no puede superar {MaxNameLength} caracteres.");
        }

        return normalized;
    }

    private static string NormalizeEmail(string value)
    {
        var normalized = (value ?? string.Empty).Trim().ToLowerInvariant();

        if (normalized.Length == 0 || !normalized.Contains('@'))
        {
            throw new DomainException("El correo electrónico no es válido.");
        }

        if (normalized.Length > MaxEmailLength)
        {
            throw new DomainException($"El correo electrónico no puede superar {MaxEmailLength} caracteres.");
        }

        return normalized;
    }

    private static string NormalizeUsername(string value)
    {
        var normalized = (value ?? string.Empty).Trim().ToLowerInvariant();

        if (normalized.Length == 0)
        {
            throw new DomainException("El nombre de usuario es obligatorio.");
        }

        if (normalized.Length > MaxUsernameLength)
        {
            throw new DomainException($"El nombre de usuario no puede superar {MaxUsernameLength} caracteres.");
        }

        return normalized;
    }
}
