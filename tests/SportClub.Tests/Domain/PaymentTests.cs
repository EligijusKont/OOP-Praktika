using SportClub.Core.Domain;

namespace SportClub.Tests.Domain;

public class PaymentTests
{
    private static readonly DateTime PaidAt = new(2026, 12, 1, 10, 0, 0);

    [Fact]
    public void Constructor_CashWithoutManager_Throws()
    {
        Assert.Throws<ArgumentException>(() => new Payment(1, 3000, PaidAt, PaymentMethod.Cash, null));
    }

    [Fact]
    public void Constructor_OnlineWithManager_Throws()
    {
        Assert.Throws<ArgumentException>(() => new Payment(1, 3000, PaidAt, PaymentMethod.Online, 5));
    }

    [Fact]
    public void Constructor_ZeroAmount_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new Payment(1, 0, PaidAt, PaymentMethod.Online, null));
    }
}