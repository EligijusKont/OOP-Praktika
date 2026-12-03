using SportClub.Core.Exceptions;

namespace SportClub.Core.Domain;

public class Trainer : Entity
{
    public string FirstName { get; private set; }
    public string LastName { get; private set; }
    public string? Specialization { get; private set; }
    public bool IsActive { get; private set; }

    public string FullName => $"{FirstName} {LastName}";

    public Trainer(string firstName, string lastName, string? specialization)
    {
        FirstName = RequireText(firstName, "Vardas");
        LastName = RequireText(lastName, "Pavardė");
        Specialization = NormalizeOptional(specialization);
        IsActive = true;
    }

    public void Update(string firstName, string lastName, string? specialization)
    {
        FirstName = RequireText(firstName, "Vardas");
        LastName = RequireText(lastName, "Pavardė");
        Specialization = NormalizeOptional(specialization);
    }

    public void Deactivate() => IsActive = false;

    private static string RequireText(string value, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ValidationException($"Laukas „{fieldName}“ privalomas.");
        return value.Trim();
    }

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}