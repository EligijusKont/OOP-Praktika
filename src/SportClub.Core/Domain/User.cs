using System.Net.Mail;
using SportClub.Core.Exceptions;

namespace SportClub.Core.Domain;

public abstract class User : Entity
{
    public string FirstName { get; private set; }
    public string LastName { get; private set; }
    public string Email { get; }
    public string? Phone { get; private set; }
    public string PasswordHash { get; private set; }
    public bool IsBlocked { get; private set; }
    public DateTime CreatedAt { get; }

    public string FullName => $"{FirstName} {LastName}";

    public abstract UserRole Role { get; }

    protected User(string firstName, string lastName, string email, string? phone,
                   string passwordHash, DateTime createdAt)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(passwordHash);

        FirstName = RequireText(firstName, "Vardas");
        LastName = RequireText(lastName, "Pavardė");
        Email = NormalizeEmail(email);
        Phone = NormalizePhone(phone);
        PasswordHash = passwordHash;
        CreatedAt = createdAt;
    }

    public void UpdateContacts(string firstName, string lastName, string? phone)
    {
        FirstName = RequireText(firstName, "Vardas");
        LastName = RequireText(lastName, "Pavardė");
        Phone = NormalizePhone(phone);
    }

    public void ChangePasswordHash(string passwordHash)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(passwordHash);
        PasswordHash = passwordHash;
    }

    public void Block() => IsBlocked = true;

    public void Unblock() => IsBlocked = false;

    private static string RequireText(string value, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ValidationException($"Laukas „{fieldName}“ privalomas.");

        return value.Trim();
    }

    private static string NormalizeEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ValidationException("Laukas „El. paštas“ privalomas.");

        var normalized = email.Trim().ToLowerInvariant();

        if (!MailAddress.TryCreate(normalized, out var parsed) || parsed.Address != normalized)
            throw new ValidationException("Neteisingas el. pašto adresas.");

        return normalized;
    }

    private static string? NormalizePhone(string? phone)
        => string.IsNullOrWhiteSpace(phone) ? null : phone.Trim();
}