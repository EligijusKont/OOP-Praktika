using SportClub.Core.Domain;

namespace SportClub.Core.Interfaces;

public interface IUserRepository : IRepository<User>
{
    User? GetByEmail(string email);
    IReadOnlyList<Member> SearchMembers(string text);
    void Update(User user);
}