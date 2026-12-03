using SportClub.Core.Exceptions;

namespace SportClub.Core.Services;

public static class PasswordPolicy
{
    public const int MinLength = 8;

    public static void Validate(string password)
    {
        if (string.IsNullOrEmpty(password) || password.Length < MinLength)
            throw new ValidationException($"Slaptažodis turi būti bent {MinLength} simbolių.");
    }
}