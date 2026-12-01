namespace SportClub.Core.Domain;

public abstract class Entity
{
    public int Id { get; private set; }

    public void AssignId(int id)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);

        if (Id != 0)
            throw new InvalidOperationException("Id jau priskirtas.");
        
        Id = id;
    }
}
