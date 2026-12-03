using System.Globalization;
using SportClub.Core.Domain;

namespace SportClub.WinForms.Helpers;

internal static class Texts
{
    private static readonly CultureInfo Lithuanian = CultureInfo.GetCultureInfo("lt-LT");

    public static string Money(int cents) => (cents / 100m).ToString("0.00", Lithuanian) + " €";

    public static string FormatDate(DateOnly date) => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    public static string FormatDateTime(DateTime dateTime) =>
        dateTime.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);

    public static string YesNo(bool value) => value ? "Taip" : "Ne";

    public static string Of(UserRole role) => role switch
    {
        UserRole.Admin => "Administratorius",
        UserRole.Manager => "Vadybininkas",
        _ => "Narys"
    };

    public static string Of(PlanType type) => type == PlanType.TimeBased ? "Laikinis" : "Apsilankymų";

    public static string Of(MembershipStatus status) => status switch
    {
        MembershipStatus.Active => "Galioja",
        MembershipStatus.Suspended => "Sustabdyta",
        MembershipStatus.Expired => "Pasibaigusi",
        _ => "Apsilankymai išnaudoti"
    };

    public static string Of(SuspensionStatus status) => status switch
    {
        SuspensionStatus.Pending => "Laukia sprendimo",
        SuspensionStatus.Approved => "Patvirtintas",
        _ => "Atmestas"
    };

    public static string Of(PaymentMethod method) => method == PaymentMethod.Online ? "Internetu" : "Grynais";

    public static string Describe(Membership? membership, DateOnly today)
    {
        if (membership is null)
            return "Narystės nėra";
        var text = $"{Of(membership.GetStatus(today))}, iki {FormatDate(membership.EndDate)}";
        return membership is VisitBasedMembership visitBased
            ? $"{text}, liko apsilankymų: {visitBased.VisitsLeft}"
            : text;
    }
}
