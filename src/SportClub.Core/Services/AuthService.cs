using SportClub.Core.Domain;
using SportClub.Core.Exceptions;
using SportClub.Core.Interfaces;

namespace SportClub.Core.Services;

public class AuthService
{
    private readonly IUserRepository _users;
    private readonly IPasswordHasher _hasher;
    private readonly IClock _clock;

    public AuthService(IUserRepository users, IPasswordHasher hasher, IClock clock)
    {
        _users = users;
        _hasher = hasher;
        _clock = clock;
    }

    public Member Register(string firstName, string lastName, string email, string? phone, string password)
    {
        PasswordPolicy.Validate(password);
        var member = new Member(firstName, lastName, email, phone, _hasher.Hash(password), _clock.Now);
        if (_users.GetByEmail(member.Email) is not null)
            throw new BusinessRuleException("Vartotojas su tokiu el. paštu jau yra.");

        _users.Add(member);
        return member;
    }

    public User Login(string email, string password)
    {
        var user = _users.GetByEmail((email ?? "").Trim().ToLowerInvariant());
        if (user is null || !_hasher.Verify(password ?? "", user.PasswordHash))
            throw new LoginFailedException("Neteisingas el. paštas arba slaptažodis.");
        if (user.IsBlocked)
            throw new LoginFailedException("Paskyra užblokuota. Kreipkitės į administraciją.");
        return user;
    }

    public void ChangePassword(User user, string oldPassword, string newPassword)
    {
        if (!_hasher.Verify(oldPassword ?? "", user.PasswordHash))
            throw new ValidationException("Dabartinis slaptažodis neteisingas.");
        PasswordPolicy.Validate(newPassword);

        user.ChangePasswordHash(_hasher.Hash(newPassword));
        _users.Update(user);
    }
}