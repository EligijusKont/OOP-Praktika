using SportClub.Core.Domain;
using SportClub.Core.Exceptions;
using SportClub.Data;
using SportClub.WinForms.Helpers;

namespace SportClub.WinForms.Forms;

internal class MemberForm : MainFormBase
{
    private readonly Member _member;

    private readonly Label _currentMembership = Ui.CreateLabel();
    private readonly DataGridView _plans = Ui.CreateGrid();

    private readonly DataGridView _membershipHistory = Ui.CreateGrid();
    private readonly DataGridView _payments = Ui.CreateGrid();
    private readonly DataGridView _visits = Ui.CreateGrid();

    private readonly DateTimePicker _suspensionStart = Ui.CreateDatePicker();
    private readonly NumericUpDown _suspensionDays = Ui.CreateNumber(Suspension.MinDays, Suspension.MaxDays, 7);
    private readonly TextBox _suspensionReason = Ui.CreateTextBox();
    private readonly DataGridView _suspensions = Ui.CreateGrid();

    private readonly DataGridView _schedule = Ui.CreateGrid();
    private readonly DataGridView _bookings = Ui.CreateGrid();

    public MemberForm(AppServices app, Member member) : base(app, member)
    {
        _member = member;

        AddTab("Narystė", Ui.Stack(
            Ui.CreateHeader("Dabartinė narystė"),
            _currentMembership,
            Ui.Row(Ui.CreateButton("Pratęsti narystę tuo pačiu planu", Extend)),
            Ui.CreateHeader("Narystės planai"),
            _plans,
            Ui.Row(Ui.CreateButton("Pirkti pasirinktą planą", Buy))), RefreshMembership);

        AddTab("Istorija", Ui.Stack(
            Ui.CreateHeader("Narystės"), _membershipHistory,
            Ui.CreateHeader("Mokėjimai"), _payments,
            Ui.CreateHeader("Apsilankymai"), _visits), RefreshHistory);

        AddTab("Sustabdymas", Ui.Stack(
            Ui.CreateHeader("Naujas sustabdymo prašymas"),
            Ui.Fields(
                ("Pradžios data", _suspensionStart),
                ($"Dienų skaičius ({Suspension.MinDays}–{Suspension.MaxDays})", _suspensionDays),
                ("Priežastis", _suspensionReason)),
            Ui.Row(Ui.CreateButton("Pateikti prašymą", RequestSuspension)),
            Ui.CreateHeader("Dabartinės narystės sustabdymai"),
            _suspensions), RefreshSuspensions);

        AddTab("Treniruotės", Ui.Stack(
            Ui.CreateHeader("Artimiausios treniruotės"),
            _schedule,
            Ui.Row(Ui.CreateButton("Registruotis į pasirinktą", Book)),
            Ui.CreateHeader("Mano registracijos"),
            _bookings,
            Ui.Row(Ui.CreateButton("Atšaukti pasirinktą registraciją", CancelBooking))), RefreshTrainings);

        AddProfileTab(member);
    }

    private void RefreshMembership()
    {
        var current = App.Memberships.GetCurrent(_member.Id);
        _currentMembership.Text = current is null
            ? "Narystės neturite. Pasirinkite planą ir jį nusipirkite."
            : $"{App.Plans.GetById(current.PlanId).Name}: {Texts.Describe(current, Today)}";

        _plans.Show(App.Plans.GetActive(),
            ("Planas", p => p.Name),
            ("Tipas", p => Texts.Of(p.Type)),
            ("Kaina", p => Texts.Money(p.PriceCents)),
            ("Trukmė (d.)", p => p.DurationDays),
            ("Apsilankymai", p => p.VisitCount?.ToString() ?? "neriboti"));
    }

    private void Buy()
    {
        var bought = Ui.Try(() =>
        {
            var plan = _plans.RequireSelected<MembershipPlan>("planą");
            if (!Ui.Confirm($"Mokėjimas internetu (imitacija): {Texts.Money(plan.PriceCents)}.\nApmokėti?"))
                return;
            App.Memberships.Buy(_member, plan.Id, PaymentMethod.Online, null);
            Ui.Info("Apmokėta. Narystė aktyvuota.");
        });
        if (bought)
            RefreshMembership();
    }

    private void Extend()
    {
        var extended = Ui.Try(() =>
        {
            var current = App.Memberships.GetCurrent(_member.Id)
                          ?? throw new BusinessRuleException("Neturite narystės, kurią būtų galima pratęsti.");
            var plan = App.Plans.GetById(current.PlanId);
            if (!Ui.Confirm($"Pratęsimas planu „{plan.Name}“: {Texts.Money(plan.PriceCents)}.\nApmokėti internetu (imitacija)?"))
                return;
            App.Memberships.Extend(_member, PaymentMethod.Online, null);
            Ui.Info("Narystė pratęsta.");
        });
        if (extended)
            RefreshMembership();
    }

    private void RefreshHistory()
    {
        _membershipHistory.Show(App.Memberships.GetHistory(_member.Id),
            ("Planas", m => App.Plans.GetById(m.PlanId).Name),
            ("Pradžia", m => Texts.FormatDate(m.StartDate)),
            ("Pabaiga", m => Texts.FormatDate(m.EndDate)),
            ("Būsena", m => Texts.Describe(m, Today)));

        _payments.Show(App.Memberships.GetPayments(_member.Id),
            ("Data", p => Texts.FormatDateTime(p.PaidAt)),
            ("Suma", p => Texts.Money(p.AmountCents)),
            ("Būdas", p => Texts.Of(p.Method)));

        _visits.Show(App.Visits.GetForMember(_member.Id),
            ("Apsilankymo laikas", v => Texts.FormatDateTime(v.VisitedAt)));
    }

    private void RefreshSuspensions()
    {
        _suspensionStart.MinDate = DateTime.Today;
        var current = App.Memberships.GetCurrent(_member.Id);
        _suspensions.Show(current?.Suspensions ?? [],
            ("Pradžia", s => Texts.FormatDate(s.StartDate)),
            ("Dienų", s => s.Days),
            ("Pabaiga", s => Texts.FormatDate(s.EndDate)),
            ("Priežastis", s => s.Reason),
            ("Būsena", s => Texts.Of(s.Status)));
    }

    private void RequestSuspension()
    {
        var requested = Ui.Try(() =>
        {
            App.Suspensions.Request(_member, DateOnly.FromDateTime(_suspensionStart.Value),
                (int)_suspensionDays.Value, _suspensionReason.Text);
            Ui.Info("Prašymas pateiktas. Jį peržiūrės vadybininkas.");
        });
        if (!requested)
            return;
        _suspensionReason.Clear();
        RefreshSuspensions();
    }

    private void RefreshTrainings()
    {
        _schedule.Show(App.Trainings.GetSchedule(),
            ("Treniruotė", s => s.Title),
            ("Treneris", s => App.Trainers.GetById(s.TrainerId).FullName),
            ("Pradžia", s => Texts.FormatDateTime(s.StartsAt)),
            ("Trukmė (min.)", s => s.DurationMinutes),
            ("Laisvos vietos", s => $"{App.Trainings.GetFreeSpots(s)} iš {s.Capacity}"));

        var rows = App.Trainings.GetMemberBookings(_member.Id)
            .Select(b => new BookingRow(b, App.Trainings.GetSession(b.TrainingSessionId)));
        _bookings.Show(rows,
            ("Treniruotė", r => r.Session.Title),
            ("Pradžia", r => Texts.FormatDateTime(r.Session.StartsAt)),
            ("Registracija", r => Texts.FormatDateTime(r.Booking.BookedAt)),
            ("Būsena", r => r.Booking.IsCancelled || r.Session.IsCancelled ? "Atšaukta" : "Aktyvi"));
    }

    private void Book()
    {
        var booked = Ui.Try(() =>
        {
            var session = _schedule.RequireSelected<TrainingSession>("treniruotę");
            App.Trainings.Book(_member, session.Id);
            Ui.Info($"Užregistruota į „{session.Title}“.");
        });
        if (booked)
            RefreshTrainings();
    }

    private void CancelBooking()
    {
        var cancelled = Ui.Try(() =>
        {
            var row = _bookings.RequireSelected<BookingRow>("registraciją");
            if (!Ui.Confirm($"Atšaukti registraciją į „{row.Session.Title}“?"))
                return;
            App.Trainings.CancelBooking(_member, row.Booking.Id);
        });
        if (cancelled)
            RefreshTrainings();
    }

    private record BookingRow(Booking Booking, TrainingSession Session);
}
