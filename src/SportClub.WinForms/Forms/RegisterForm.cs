using SportClub.Core.Exceptions;
using SportClub.Core.Services;
using SportClub.Data;
using SportClub.WinForms.Helpers;

namespace SportClub.WinForms.Forms;

internal class RegisterForm : Form
{
    private readonly AppServices _app;
    private readonly TextBox _firstName = Ui.CreateTextBox();
    private readonly TextBox _lastName = Ui.CreateTextBox();
    private readonly TextBox _email = Ui.CreateTextBox();
    private readonly TextBox _phone = Ui.CreateTextBox();
    private readonly TextBox _password = Ui.CreateTextBox(password: true);
    private readonly TextBox _repeat = Ui.CreateTextBox(password: true);

    public string RegisteredEmail { get; private set; } = "";

    public RegisterForm(AppServices app)
    {
        _app = app;
        var registerButton = Ui.CreateButton("Registruotis", Register);
        AcceptButton = registerButton;

        Ui.SetupDialog(this, "Nario registracija",
            Ui.CreateHeader("Nauja paskyra"),
            Ui.Fields(
                ("Vardas", _firstName),
                ("Pavardė", _lastName),
                ("El. paštas", _email),
                ("Telefonas (nebūtina)", _phone),
                ($"Slaptažodis (min. {PasswordPolicy.MinLength})", _password),
                ("Pakartokite slaptažodį", _repeat)),
            Ui.Row(registerButton, Ui.CreateButton("Atšaukti", Close)));
    }

    private void Register() => Ui.Try(() =>
    {
        if (_password.Text != _repeat.Text)
            throw new ValidationException("Slaptažodžiai nesutampa.");

        var member = _app.Auth.Register(_firstName.Text, _lastName.Text, _email.Text, _phone.Text, _password.Text);
        RegisteredEmail = member.Email;
        DialogResult = DialogResult.OK;
    });
}
