using SportClub.Core.Domain;
using SportClub.Core.Exceptions;
using SportClub.Data;
using SportClub.WinForms.Helpers;

namespace SportClub.WinForms.Forms;

internal abstract class MainFormBase : Form
{
    private readonly TabControl _tabs = new() { Dock = DockStyle.Fill };
    private readonly Dictionary<TabPage, Action> _refreshers = new();

    protected AppServices App { get; }
    protected DateOnly Today => App.Clock.Today;

    protected MainFormBase(AppServices app, User user)
    {
        App = app;
        Text = $"Sporto klubas – {Texts.Of(user.Role)}";
        StartPosition = FormStartPosition.CenterScreen;
        Size = new Size(1150, 720);
        MinimumSize = new Size(900, 550);

        var bottomBar = Ui.Row(
            Ui.CreateLabel($"Prisijungęs: {user.FullName} ({Texts.Of(user.Role)})"),
            Ui.CreateButton("Atsijungti", () => DialogResult = DialogResult.Retry));

        var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1 };
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.Controls.Add(_tabs);
        root.Controls.Add(bottomBar);
        Controls.Add(root);

        _tabs.SelectedIndexChanged += (_, _) => RefreshCurrentTab();
    }

    protected void AddTab(string title, Control content, Action refresh)
    {
        var page = new TabPage(title);
        page.Controls.Add(content);
        _tabs.TabPages.Add(page);
        _refreshers[page] = refresh;
    }

    protected void AddProfileTab(User user)
    {
        var firstName = Ui.CreateTextBox();
        var lastName = Ui.CreateTextBox();
        var phone = Ui.CreateTextBox();
        var oldPassword = Ui.CreateTextBox(password: true);
        var newPassword = Ui.CreateTextBox(password: true);
        var repeatPassword = Ui.CreateTextBox(password: true);

        void Refresh()
        {
            firstName.Text = user.FirstName;
            lastName.Text = user.LastName;
            phone.Text = user.Phone;
        }

        void SaveContacts()
        {
            if (!Ui.Try(() => App.Users.UpdateContacts(user.Id, firstName.Text, lastName.Text, phone.Text)))
                return;
            user.UpdateContacts(firstName.Text, lastName.Text, phone.Text);
            Ui.Info("Kontaktai išsaugoti.");
        }

        void ChangePassword()
        {
            var changed = Ui.Try(() =>
            {
                if (newPassword.Text != repeatPassword.Text)
                    throw new ValidationException("Nauji slaptažodžiai nesutampa.");
                App.Auth.ChangePassword(user, oldPassword.Text, newPassword.Text);
            });
            if (!changed)
                return;
            oldPassword.Clear();
            newPassword.Clear();
            repeatPassword.Clear();
            Ui.Info("Slaptažodis pakeistas.");
        }

        AddTab("Profilis", Ui.Stack(
            Ui.CreateHeader($"Kontaktai ({user.Email})"),
            Ui.Fields(("Vardas", firstName), ("Pavardė", lastName), ("Telefonas", phone)),
            Ui.Row(Ui.CreateButton("Išsaugoti kontaktus", SaveContacts)),
            Ui.CreateHeader("Slaptažodžio keitimas"),
            Ui.Fields(("Dabartinis", oldPassword), ("Naujas", newPassword), ("Pakartokite naują", repeatPassword)),
            Ui.Row(Ui.CreateButton("Keisti slaptažodį", ChangePassword))), Refresh);
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        RefreshCurrentTab();
    }

    private void RefreshCurrentTab()
    {
        if (_tabs.SelectedTab is { } page && _refreshers.TryGetValue(page, out var refresh))
            Ui.Try(refresh);
    }
}
