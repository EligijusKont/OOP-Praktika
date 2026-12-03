using Microsoft.Data.Sqlite;
using SportClub.Core.Domain;
using SportClub.Core.Interfaces;

namespace SportClub.Data.Repositories;

public class SqliteUserRepository : SqliteRepository<User>, IUserRepository
{
    public SqliteUserRepository(SqliteSession session) : base(session)
    {
    }

    public User? GetById(int id) => QuerySingle("SELECT * FROM Users WHERE Id = @id;", ("@id", id));

    public IReadOnlyList<User> GetAll() => Query("SELECT * FROM Users ORDER BY Role, LastName, FirstName;");

    public User? GetByEmail(string email) =>
        QuerySingle("SELECT * FROM Users WHERE Email = @email;", ("@email", email));

    public IReadOnlyList<Member> SearchMembers(string text) =>
        Query("""
              SELECT * FROM Users
              WHERE Role = 'Member'
                AND (FirstName LIKE @text OR LastName LIKE @text OR Email LIKE @text OR Phone LIKE @text)
              ORDER BY LastName, FirstName;
              """, ("@text", $"%{text.Trim()}%"))
            .OfType<Member>()
            .ToList();

    public int Add(User user) =>
        Insert(user, """
                     INSERT INTO Users (FirstName, LastName, Email, Phone, PasswordHash, Role, IsBlocked, CreatedAt)
                     VALUES (@first, @last, @email, @phone, @hash, @role, @blocked, @created);
                     """,
            ("@first", user.FirstName), ("@last", user.LastName), ("@email", user.Email),
            ("@phone", user.Phone), ("@hash", user.PasswordHash), ("@role", user.Role),
            ("@blocked", user.IsBlocked), ("@created", user.CreatedAt));

    public void Update(User user) =>
        Execute("""
                UPDATE Users
                SET FirstName = @first, LastName = @last, Phone = @phone, PasswordHash = @hash, IsBlocked = @blocked
                WHERE Id = @id;
                """,
            ("@first", user.FirstName), ("@last", user.LastName), ("@phone", user.Phone),
            ("@hash", user.PasswordHash), ("@blocked", user.IsBlocked), ("@id", user.Id));

    protected override User Map(SqliteDataReader reader)
    {
        var firstName = reader.ReadText("FirstName");
        var lastName = reader.ReadText("LastName");
        var email = reader.ReadText("Email");
        var phone = reader.ReadTextOrNull("Phone");
        var hash = reader.ReadText("PasswordHash");
        var createdAt = reader.ReadDateTime("CreatedAt");

        User user = reader.ReadEnum<UserRole>("Role") switch
        {
            UserRole.Admin => new Admin(firstName, lastName, email, phone, hash, createdAt),
            UserRole.Manager => new Manager(firstName, lastName, email, phone, hash, createdAt),
            _ => new Member(firstName, lastName, email, phone, hash, createdAt)
        };
        user.AssignId(reader.ReadInt("Id"));
        if (reader.ReadBool("IsBlocked"))
            user.Block();
        return user;
    }
}
