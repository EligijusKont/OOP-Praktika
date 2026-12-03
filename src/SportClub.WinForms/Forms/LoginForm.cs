using SportClub.Core.Domain;
using SportClub.Data;
using SportClub.WinForms.Helpers;

namespace SportClub.WinForms.Forms;

internal class LoginForm : Form
{
    private readonly AppServices _app;
    private readonly TextBox _email = Ui.CreateTextBox();
    private readonly TextBox _password = Ui.CreateTextBox(password: true);

    public User? LoggedInUser { get; private set; }

    public LoginForm(AppServices app)
    {
        _app = app;
        var loginButton = Ui.CreateButton("Prisijungti", Login);
        AcceptButton = loginButton;

        Ui.SetupDialog(this, "Sporto klubas – prisijungimas",
            Ui.CreateHeader("Prisijungimas"),
            Ui.Fields(("El. paštas", _email), ("Slaptažodis", _password)),
            Ui.Row(loginButton, Ui.CreateButton("Registruotis", Register)));
        StartPosition = FormStartPosition.CenterScreen;
    }

    private void Login() => Ui.Try(() =>
    {
        LoggedInUser = _app.Auth.Login(_email.Text, _password.Text);
        DialogResult = DialogResult.OK;
    });

    private void Register()
    {
        using var form = new RegisterForm(_app);
        if (form.ShowDialog(this) != DialogResult.OK)
            return;

        _email.Text = form.RegisteredEmail;
        _password.Clear();
        _password.Focus();
        Ui.Info("Registracija sėkminga. Dabar prisijunkite.");
    }
}
