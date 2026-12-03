using SportClub.Core.Domain;
using SportClub.Core.Exceptions;
using SportClub.Data;
using SportClub.WinForms.Helpers;

namespace SportClub.WinForms.Forms;

internal class ManagerForm : MainFormBase
{
    private readonly Manager _manager;

    private readonly TextBox _search = Ui.CreateTextBox();
    private readonly DataGridView _members = Ui.CreateGrid();
    private readonly ComboBox _salePlan = Ui.CreateComboBox();

    private readonly DataGridView _pending = Ui.CreateGrid();

    private readonly TextBox _sessionTitle = Ui.CreateTextBox();
    private readonly ComboBox _sessionTrainer = Ui.CreateComboBox();
    private readonly DateTimePicker _sessionStart = Ui.CreateDatePicker(withTime: true);
    private readonly NumericUpDown _sessionDuration = Ui.CreateNumber(15, 300, 60);
    private readonly NumericUpDown _sessionCapacity = Ui.CreateNumber(1, 100, 10);
    private readonly DataGridView _sessions = Ui.CreateGrid();
    private readonly DataGridView _participants = Ui.CreateGrid();

    private readonly DataGridView _expiring = Ui.CreateGrid();

    public ManagerForm(AppServices app, Manager manager) : base(app, manager)
    {
        _manager = manager;
        _salePlan.DisplayMember = nameof(MembershipPlan.Name);
        _sessionTrainer.DisplayMember = nameof(Trainer.FullName);
        _sessionStart.Value = DateTime.Today.AddDays(1).AddHours(18);

        AddTab("Nariai", Ui.Stack(
            Ui.Row(Ui.CreateLabel("Paieška (vardas, pavardė, el. paštas, tel.):"), _search,
                Ui.CreateButton("Ieškoti", RefreshMembers)),
            _members,
            Ui.Row(
                Ui.CreateButton("Pažymėti apsilankymą", CheckIn),
                Ui.CreateButton("Redaguoti kontaktus", EditContacts),
                Ui.CreateButton("Blokuoti", () => SetBlocked(true)),
                Ui.CreateButton("Atblokuoti", () => SetBlocked(false))),
            Ui.Row(
                Ui.CreateLabel("Pardavimas grynaisiais:"), _salePlan,
                Ui.CreateButton("Parduoti narystę", SellMembership),
                Ui.CreateButton("Pratęsti narystę", ExtendMembership))), RefreshMembers);

        AddTab("Sustabdymai", Ui.Stack(
            Ui.CreateHeader("Laukiantys sustabdymo prašymai"),
            _pending,
            Ui.Row(
                Ui.CreateButton("Patvirtinti", () => DecideSuspension(approve: true)),
                Ui.CreateButton("Atmesti", () => DecideSuspension(approve: false)))), RefreshPending);

        AddTab("Treniruotės", Ui.Stack(
            Ui.CreateHeader("Nauja grupinė treniruotė"),
            Ui.Fields(
                ("Pavadinimas", _sessionTitle),
                ("Treneris", _sessionTrainer),
                ("Pradžia", _sessionStart),
                ("Trukmė (min.)", _sessionDuration),
                ("Vietų skaičius", _sessionCapacity)),
            Ui.Row(Ui.CreateButton("Sukurti treniruotę", CreateSession)),
            Ui.CreateHeader("Artimiausios treniruotės"),
            _sessions,
            Ui.Row(
                Ui.CreateButton("Rodyti dalyvius", ShowParticipants),
                Ui.CreateButton("Atšaukti treniruotę", CancelSession)),
            Ui.CreateHeader("Pasirinktos treniruotės dalyviai"),
            _participants), RefreshSessions);

        AddTab("Baigiasi per 7 d.", Ui.Stack(
            Ui.CreateHeader("Narystės, kurios baigiasi per artimiausias 7 dienas"),
            _expiring), RefreshExpiring);

        AddProfileTab(manager);
    }

    private void RefreshMembers()
    {
        _salePlan.DataSource = App.Plans.GetActive().ToList();
        _members.Show(App.Users.SearchMembers(_search.Text),
            ("Narys", m => m.FullName),
            ("El. paštas", m => m.Email),
            ("Telefonas", m => m.Phone),
            ("Narystė", m => Texts.Describe(App.Memberships.GetCurrent(m.Id), Today)),
            ("Užblokuotas", m => Texts.YesNo(m.IsBlocked)));
    }

    private void RunOnSelectedMember(Action<Member> action)
    {
        if (Ui.Try(() => action(_members.RequireSelected<Member>("narį"))))
            RefreshMembers();
    }

    private void CheckIn() => RunOnSelectedMember(member =>
    {
        App.Visits.CheckIn(member.Id, _manager);
        Ui.Info($"Apsilankymas pažymėtas: {member.FullName}.\n" +
                Texts.Describe(App.Memberships.GetCurrent(member.Id), Today));
    });

    private void EditContacts() => RunOnSelectedMember(member =>
    {
        using var dialog = new ContactsDialog(member);
        if (dialog.ShowDialog(this) == DialogResult.OK)
            App.Users.UpdateContacts(member.Id, dialog.FirstName, dialog.LastName, dialog.Phone);
    });

    private void SetBlocked(bool blocked) => RunOnSelectedMember(member =>
    {
        if (blocked)
            App.Users.Block(_manager, member.Id);
        else
            App.Users.Unblock(_manager, member.Id);
    });

    private void SellMembership() => RunOnSelectedMember(member =>
    {
        if (_salePlan.SelectedItem is not MembershipPlan plan)
            throw new ValidationException("Pasirinkite planą.");
        if (!Ui.Confirm($"{member.FullName}: planas „{plan.Name}“.\nGauta grynaisiais {Texts.Money(plan.PriceCents)}?"))
            return;
        App.Memberships.Buy(member, plan.Id, PaymentMethod.Cash, _manager);
        Ui.Info("Narystė parduota.");
    });

    private void ExtendMembership() => RunOnSelectedMember(member =>
    {
        var current = App.Memberships.GetCurrent(member.Id)
                      ?? throw new BusinessRuleException("Narys neturi narystės.");
        var plan = App.Plans.GetById(current.PlanId);
        if (!Ui.Confirm($"{member.FullName}: pratęsti planą „{plan.Name}“.\nGauta grynaisiais {Texts.Money(plan.PriceCents)}?"))
            return;
        App.Memberships.Extend(member, PaymentMethod.Cash, _manager);
        Ui.Info("Narystė pratęsta.");
    });

    private void RefreshPending()
    {
        var rows = App.Suspensions.GetPending().Select(s =>
        {
            var membership = App.Memberships.GetById(s.MembershipId);
            return new PendingRow(s, App.Users.GetById(membership.MemberId).FullName);
        });
        _pending.Show(rows,
            ("Narys", r => r.MemberName),
            ("Pradžia", r => Texts.FormatDate(r.Suspension.StartDate)),
            ("Dienų", r => r.Suspension.Days),
            ("Priežastis", r => r.Suspension.Reason),
            ("Pateikta", r => Texts.FormatDateTime(r.Suspension.RequestedAt)));
    }

    private void DecideSuspension(bool approve)
    {
        var decided = Ui.Try(() =>
        {
            var row = _pending.RequireSelected<PendingRow>("prašymą");
            if (approve)
                App.Suspensions.Approve(row.Suspension.Id, _manager);
            else
                App.Suspensions.Reject(row.Suspension.Id, _manager);
        });
        if (decided)
            RefreshPending();
    }

    private void RefreshSessions()
    {
        _sessionTrainer.DataSource = App.Trainers.GetActive().ToList();
        _sessions.Show(App.Trainings.GetSchedule(),
            ("Treniruotė", s => s.Title),
            ("Treneris", s => App.Trainers.GetById(s.TrainerId).FullName),
            ("Pradžia", s => Texts.FormatDateTime(s.StartsAt)),
            ("Trukmė (min.)", s => s.DurationMinutes),
            ("Užimta vietų", s => $"{s.Capacity - App.Trainings.GetFreeSpots(s)} iš {s.Capacity}"));
        _participants.Show(Array.Empty<Member>(), ("Narys", m => m.FullName));
    }

    private void CreateSession()
    {
        var created = Ui.Try(() =>
        {
            if (_sessionTrainer.SelectedItem is not Trainer trainer)
                throw new ValidationException("Pasirinkite trenerį.");
            App.Trainings.CreateSession(_sessionTitle.Text, trainer.Id, _sessionStart.Value,
                (int)_sessionDuration.Value, (int)_sessionCapacity.Value);
        });
        if (!created)
            return;
        _sessionTitle.Clear();
        RefreshSessions();
    }

    private void ShowParticipants() => Ui.Try(() =>
    {
        var session = _sessions.RequireSelected<TrainingSession>("treniruotę");
        _participants.Show(App.Trainings.GetParticipants(session.Id),
            ("Narys", m => m.FullName),
            ("El. paštas", m => m.Email),
            ("Telefonas", m => m.Phone));
    });

    private void CancelSession()
    {
        var cancelled = Ui.Try(() =>
        {
            var session = _sessions.RequireSelected<TrainingSession>("treniruotę");
            if (!Ui.Confirm($"Atšaukti treniruotę „{session.Title}“? Bus atšauktos ir visos registracijos."))
                return;
            App.Trainings.CancelSession(session.Id);
        });
        if (cancelled)
            RefreshSessions();
    }

    private void RefreshExpiring()
    {
        var rows = App.Memberships.GetExpiringSoon(7)
            .Select(m => new ExpiringRow(m, App.Users.GetById(m.MemberId)));
        _expiring.Show(rows,
            ("Narys", r => r.Member.FullName),
            ("El. paštas", r => r.Member.Email),
            ("Telefonas", r => r.Member.Phone),
            ("Planas", r => App.Plans.GetById(r.Membership.PlanId).Name),
            ("Narystė", r => Texts.Describe(r.Membership, Today)));
    }

    private record PendingRow(Suspension Suspension, string MemberName);

    private record ExpiringRow(Membership Membership, User Member);
}
