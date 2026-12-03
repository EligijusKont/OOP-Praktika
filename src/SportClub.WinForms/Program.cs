using SportClub.Core.Domain;
using SportClub.Core.Services;
using SportClub.Data;
using SportClub.WinForms.Forms;
using SportClub.WinForms.Helpers;

namespace SportClub.WinForms;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) => Ui.ShowError(e.Exception);

        try
        {
            var databasePath = Path.Combine(AppContext.BaseDirectory, "sportclub.db");
            using var app = new AppServices($"Data Source={databasePath}", new SystemClock());
            RunLoginLoop(app);
        }
        catch (Exception ex)
        {
            Ui.ShowError(ex);
        }
    }

    private static void RunLoginLoop(AppServices app)
    {
        while (true)
        {
            using var login = new LoginForm(app);
            if (login.ShowDialog() != DialogResult.OK || login.LoggedInUser is null)
                return;

            using MainFormBase main = login.LoggedInUser switch
            {
                Admin admin => new AdminForm(app, admin),
                Manager manager => new ManagerForm(app, manager),
                Member member => new MemberForm(app, member),
                _ => throw new InvalidOperationException("Nežinoma rolė.")
            };
            if (main.ShowDialog() != DialogResult.Retry)
                return;
        }
    }
}
