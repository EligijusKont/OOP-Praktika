namespace SportClub.Core.Interfaces;

public interface IUnitOfWork
{
    void Execute(Action work);
}