using SportClub.Core.Domain;
using SportClub.Core.Exceptions;
using SportClub.Core.Interfaces;

namespace SportClub.Core.Services;

public class UserService
{
    private readonly IUserRepository _users;
    private readonly IPasswordHasher _hasher;
    private readonly IClock _clock;

    public UserService(IUserRepository users, IPasswordHasher hasher, IClock clock)
    {
        _users = users;
        _hasher = hasher;
        _clock = clock;
    }

    public Manager CreateManager(string firstName, string lastName, string email, string? phone, string password)
    {
        PasswordPolicy.Validate(password);
        var manager = new Manager(firstName, lastName, email, phone, _hasher.Hash(password), _clock.Now);
        if (_users.GetByEmail(manager.Email) is not null)
            throw new BusinessRuleException("Vartotojas su tokiu el. paštu jau yra.");

        _users.Add(manager);
        return manager;
    }

    public void Block(User actor, int userId)
    {
        var target = GetAllowedTarget(actor, userId);
        if (target.Id == actor.Id)
            throw new BusinessRuleException("Negalite užblokuoti savęs.");
        target.Block();
        _users.Update(target);
    }

    public void Unblock(User actor, int userId)
    {
        var target = GetAllowedTarget(actor, userId);
        target.Unblock();
        _users.Update(target);
    }

    public void UpdateContacts(int userId, string firstName, string lastName, string? phone)
    {
        var user = GetById(userId);
        user.UpdateContacts(firstName, lastName, phone);
        _users.Update(user);
    }

    public User GetById(int userId) =>
        _users.GetById(userId) ?? throw new NotFoundException("Vartotojas nerastas.");

    public IReadOnlyList<User> GetAll() => _users.GetAll();

    public IReadOnlyList<Manager> GetManagers() => _users.GetAll().OfType<Manager>().ToList();

    public IReadOnlyList<Member> SearchMembers(string text) => _users.SearchMembers(text ?? "");

    private User GetAllowedTarget(User actor, int userId)
    {
        var target = GetById(userId);
        if (actor is not Admin && target is not Member)
            throw new BusinessRuleException("Vadybininkas gali blokuoti tik narius.");
        return target;
    }
}