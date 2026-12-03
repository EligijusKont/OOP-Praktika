using SportClub.Core.Domain;
using SportClub.Data;
using SportClub.WinForms.Helpers;

namespace SportClub.WinForms.Forms;

internal class AdminForm : MainFormBase
{
    private readonly Admin _admin;

    private readonly TextBox _managerFirstName = Ui.CreateTextBox();
    private readonly TextBox _managerLastName = Ui.CreateTextBox();
    private readonly TextBox _managerEmail = Ui.CreateTextBox();
    private readonly TextBox _managerPhone = Ui.CreateTextBox();
    private readonly TextBox _managerPassword = Ui.CreateTextBox(password: true);
    private readonly DataGridView _users = Ui.CreateGrid();

    private readonly TextBox _planName = Ui.CreateTextBox();
    private readonly ComboBox _planType = Ui.CreateComboBox();
    private readonly NumericUpDown _planPrice = Ui.CreateNumber(0, 10000, 30, decimals: 2);
    private readonly NumericUpDown _planDays = Ui.CreateNumber(1, 3650, 30);
    private readonly NumericUpDown _planVisits = Ui.CreateNumber(1, 1000, 10);
    private readonly DataGridView _plans = Ui.CreateGrid();

    private readonly TextBox _trainerFirstName = Ui.CreateTextBox();
    private readonly TextBox _trainerLastName = Ui.CreateTextBox();
    private readonly TextBox _trainerSpecialization = Ui.CreateTextBox();
    private readonly DataGridView _trainers = Ui.CreateGrid();

    private readonly DateTimePicker _statsFrom = Ui.CreateDatePicker();
    private readonly DateTimePicker _statsTo = Ui.CreateDatePicker();
    private readonly Label _revenue = Ui.CreateLabel();
    private readonly Label _activeMembers = Ui.CreateLabel();
    private readonly DataGridView _popularPlans = Ui.CreateGrid();
    private readonly DataGridView _popularSessions = Ui.CreateGrid();

    public AdminForm(AppServices app, Admin admin) : base(app, admin)
    {
        _admin = admin;
        _planType.Items.AddRange(["Laikinis", "Apsilankymų"]);
        _planType.SelectedIndex = 0;
        _planType.SelectedIndexChanged += (_, _) => _planVisits.Enabled = SelectedPlanType == PlanType.VisitBased;
        _planVisits.Enabled = false;
        _plans.SelectionChanged += (_, _) => FillPlanFields();
        _trainers.SelectionChanged += (_, _) => FillTrainerFields();
        _statsFrom.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);

        AddTab("Vartotojai", Ui.Stack(
            Ui.CreateHeader("Naujas vadybininkas"),
            Ui.Fields(
                ("Vardas", _managerFirstName),
                ("Pavardė", _managerLastName),
                ("El. paštas", _managerEmail),
                ("Telefonas", _managerPhone),
                ("Slaptažodis", _managerPassword)),
            Ui.Row(Ui.CreateButton("Sukurti vadybininką", CreateManager)),
            Ui.CreateHeader("Visi vartotojai"),
            _users,
            Ui.Row(
                Ui.CreateButton("Blokuoti", () => SetBlocked(true)),
                Ui.CreateButton("Atblokuoti", () => SetBlocked(false)))), RefreshUsers);

        AddTab("Planai", Ui.Stack(
            Ui.CreateHeader("Narystės planas"),
            Ui.Fields(
                ("Pavadinimas", _planName),
                ("Tipas (keisti negalima)", _planType),
                ("Kaina, €", _planPrice),
                ("Trukmė, d.", _planDays),
                ("Apsilankymų skaičius", _planVisits)),
            Ui.Row(
                Ui.CreateButton("Sukurti naują", CreatePlan),
                Ui.CreateButton("Išsaugoti pasirinktą", UpdatePlan),
                Ui.CreateButton("Deaktyvuoti", DeactivatePlan),
                Ui.CreateButton("Ištrinti", DeletePlan)),
            _plans), RefreshPlans);

        AddTab("Treneriai", Ui.Stack(
            Ui.CreateHeader("Treneris"),
            Ui.Fields(
                ("Vardas", _trainerFirstName),
                ("Pavardė", _trainerLastName),
                ("Specializacija", _trainerSpecialization)),
            Ui.Row(
                Ui.CreateButton("Pridėti naują", AddTrainer),
                Ui.CreateButton("Išsaugoti pasirinktą", UpdateTrainer),
                Ui.CreateButton("Deaktyvuoti", DeactivateTrainer)),
            _trainers), RefreshTrainers);

        AddTab("Statistika", Ui.Stack(
            Ui.Row(Ui.CreateLabel("Laikotarpis nuo"), _statsFrom, Ui.CreateLabel("iki"), _statsTo,
                Ui.CreateButton("Skaičiuoti", () => Ui.Try(RefreshStatistics))),
            _revenue,
            _activeMembers,
            Ui.CreateHeader("Populiariausi planai (pirkimai ir pratęsimai)"),
            _popularPlans,
            Ui.CreateHeader("Populiariausios treniruotės (registracijos)"),
            _popularSessions), RefreshStatistics);

        AddProfileTab(admin);
    }

    private PlanType SelectedPlanType => _planType.SelectedIndex == 1 ? PlanType.VisitBased : PlanType.TimeBased;

    private int PriceCents => (int)(_planPrice.Value * 100);

    private int? VisitCountFor(PlanType type) => type == PlanType.VisitBased ? (int)_planVisits.Value : null;

    private void RefreshUsers() =>
        _users.Show(App.Users.GetAll(),
            ("Vartotojas", u => u.FullName),
            ("El. paštas", u => u.Email),
            ("Rolė", u => Texts.Of(u.Role)),
            ("Užblokuotas", u => Texts.YesNo(u.IsBlocked)),
            ("Sukurtas", u => Texts.FormatDateTime(u.CreatedAt)));

    private void CreateManager()
    {
        var created = Ui.Try(() => App.Users.CreateManager(_managerFirstName.Text, _managerLastName.Text,
            _managerEmail.Text, _managerPhone.Text, _managerPassword.Text));
        if (!created)
            return;
        foreach (var box in new[] { _managerFirstName, _managerLastName, _managerEmail, _managerPhone, _managerPassword })
            box.Clear();
        Ui.Info("Vadybininkas sukurtas.");
        RefreshUsers();
    }

    private void SetBlocked(bool blocked)
    {
        var changed = Ui.Try(() =>
        {
            var user = _users.RequireSelected<User>("vartotoją");
            if (blocked)
                App.Users.Block(_admin, user.Id);
            else
                App.Users.Unblock(_admin, user.Id);
        });
        if (changed)
            RefreshUsers();
    }

    private void RefreshPlans() =>
        _plans.Show(App.Plans.GetAll(),
            ("Planas", p => p.Name),
            ("Tipas", p => Texts.Of(p.Type)),
            ("Kaina", p => Texts.Money(p.PriceCents)),
            ("Trukmė (d.)", p => p.DurationDays),
            ("Apsilankymai", p => p.VisitCount),
            ("Aktyvus", p => Texts.YesNo(p.IsActive)));

    private void FillPlanFields()
    {
        if (_plans.Selected<MembershipPlan>() is not { } plan)
            return;
        _planName.Text = plan.Name;
        _planType.SelectedIndex = plan.Type == PlanType.VisitBased ? 1 : 0;
        _planPrice.Value = plan.PriceCents / 100m;
        _planDays.Value = plan.DurationDays;
        _planVisits.Value = plan.VisitCount ?? 10;
    }

    private void RunOnPlans(Action action)
    {
        if (Ui.Try(action))
            RefreshPlans();
    }

    private void CreatePlan() => RunOnPlans(() =>
        App.Plans.Create(_planName.Text, SelectedPlanType, PriceCents, (int)_planDays.Value,
            VisitCountFor(SelectedPlanType)));

    private void UpdatePlan() => RunOnPlans(() =>
    {
        var plan = _plans.RequireSelected<MembershipPlan>("planą");
        App.Plans.Update(plan.Id, _planName.Text, PriceCents, (int)_planDays.Value, VisitCountFor(plan.Type));
    });

    private void DeactivatePlan() => RunOnPlans(() =>
        App.Plans.Deactivate(_plans.RequireSelected<MembershipPlan>("planą").Id));

    private void DeletePlan() => RunOnPlans(() =>
    {
        var plan = _plans.RequireSelected<MembershipPlan>("planą");
        if (Ui.Confirm($"Ištrinti planą „{plan.Name}“?"))
            App.Plans.Delete(plan.Id);
    });

    private void RefreshTrainers() =>
        _trainers.Show(App.Trainers.GetAll(),
            ("Treneris", t => t.FullName),
            ("Specializacija", t => t.Specialization),
            ("Aktyvus", t => Texts.YesNo(t.IsActive)));

    private void FillTrainerFields()
    {
        if (_trainers.Selected<Trainer>() is not { } trainer)
            return;
        _trainerFirstName.Text = trainer.FirstName;
        _trainerLastName.Text = trainer.LastName;
        _trainerSpecialization.Text = trainer.Specialization;
    }

    private void RunOnTrainers(Action action)
    {
        if (Ui.Try(action))
            RefreshTrainers();
    }

    private void AddTrainer() => RunOnTrainers(() =>
        App.Trainers.Add(_trainerFirstName.Text, _trainerLastName.Text, _trainerSpecialization.Text));

    private void UpdateTrainer() => RunOnTrainers(() =>
        App.Trainers.Update(_trainers.RequireSelected<Trainer>("trenerį").Id,
            _trainerFirstName.Text, _trainerLastName.Text, _trainerSpecialization.Text));

    private void DeactivateTrainer() => RunOnTrainers(() =>
        App.Trainers.Deactivate(_trainers.RequireSelected<Trainer>("trenerį").Id));

    private void RefreshStatistics()
    {
        var from = DateOnly.FromDateTime(_statsFrom.Value);
        var to = DateOnly.FromDateTime(_statsTo.Value);
        _revenue.Text = $"Pajamos per laikotarpį: {Texts.Money(App.Statistics.GetRevenueCents(from, to))}";
        _activeMembers.Text = $"Narių su galiojančia naryste šiandien: {App.Statistics.GetActiveMemberCount()}";
        _popularPlans.Show(App.Statistics.GetPopularPlans(5), ("Planas", i => i.Name), ("Kartų", i => i.Count));
        _popularSessions.Show(App.Statistics.GetPopularSessions(5), ("Treniruotė", i => i.Name), ("Registracijų", i => i.Count));
    }
}
