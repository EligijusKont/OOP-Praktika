using SportClub.Core.Domain;

namespace SportClub.Core.Interfaces;

public interface IRepository<T> where T : Entity
{
    T? GetById(int id);
    IReadOnlyList<T> GetAll();
    int Add(T entity);
}