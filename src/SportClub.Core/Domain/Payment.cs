namespace SportClub.Core.Domain;

public class Payment : Entity
{
    public int MembershipId { get; }
    public int AmountCents { get; }
    public DateTime PaidAt { get; }
    public PaymentMethod Method { get; }
    public int? ReceivedByManagerId { get; }

    public Payment(int membershipId, int amountCents, DateTime paidAt, PaymentMethod method,
        int? receivedByManagerId)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(membershipId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amountCents);
        if (method == PaymentMethod.Cash && receivedByManagerId is null)
            throw new ArgumentException("Grynųjų mokėjimą turi priimti vadybininkas.");
        if (method == PaymentMethod.Online && receivedByManagerId is not null)
            throw new ArgumentException("Mokėjimas internetu neturi vadybininko.");

        MembershipId = membershipId;
        AmountCents = amountCents;
        PaidAt = paidAt;
        Method = method;
        ReceivedByManagerId = receivedByManagerId;
    }
}