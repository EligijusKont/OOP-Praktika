using SportClub.Core.Domain;
using SportClub.WinForms.Helpers;

namespace SportClub.WinForms.Forms;

internal class ContactsDialog : Form
{
    private readonly TextBox _firstName = Ui.CreateTextBox();
    private readonly TextBox _lastName = Ui.CreateTextBox();
    private readonly TextBox _phone = Ui.CreateTextBox();

    public string FirstName => _firstName.Text;
    public string LastName => _lastName.Text;
    public string Phone => _phone.Text;

    public ContactsDialog(User user)
    {
        _firstName.Text = user.FirstName;
        _lastName.Text = user.LastName;
        _phone.Text = user.Phone;
        var saveButton = Ui.CreateButton("Išsaugoti", () => DialogResult = DialogResult.OK);
        AcceptButton = saveButton;

        Ui.SetupDialog(this, "Kontaktų redagavimas",
            Ui.CreateHeader(user.Email),
            Ui.Fields(("Vardas", _firstName), ("Pavardė", _lastName), ("Telefonas", _phone)),
            Ui.Row(saveButton, Ui.CreateButton("Atšaukti", Close)));
    }
}
