using SportClub.Core.Domain;

namespace SportClub.Tests.Domain;

public class EntityTests
{
    private class TestEntity : Entity
    {
    }

    [Fact]
    public void AssignId_SetsId()
    {
        var entity = new TestEntity();

        entity.AssignId(5);

        Assert.Equal(5, entity.Id);
    }

    [Fact]
    public void AssignId_Twice_Throws()
    {
        var entity = new TestEntity();

        entity.AssignId(5);

        Assert.Throws<InvalidOperationException>(() => entity.AssignId(6));
    }

    [Fact]
    public void AssignId_Zero_Throws()
    {
        var entity = new TestEntity();
        
        Assert.Throws<ArgumentOutOfRangeException>(() => entity.AssignId(0));
    }
}