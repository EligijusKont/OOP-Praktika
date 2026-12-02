namespace SportClub.Core.Domain;

public class Member : User
{
    public Member(string firstName, string lastName, string email, string? phone,
                   string passwordHash, DateTime createdAt)
        : base(firstName, lastName, email, phone, passwordHash, createdAt)
    {
    }

    public override UserRole Role => UserRole.Member;
}