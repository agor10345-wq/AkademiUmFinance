using System.Windows;
using AkademiUmFinance.Views;

namespace AkademiUmFinance
{
    public partial class App : Application
    {
        private void Application_Startup(object sender, StartupEventArgs e)
        {
            var login = new LoginWindow();
            if (login.ShowDialog() == true && login.AuthenticatedUser != null)
            {
                var main = new MainWindow(login.AuthenticatedUser);
                MainWindow = main;
                ShutdownMode = ShutdownMode.OnMainWindowClose;
                main.Show();
            }
            else
            {
                Shutdown();
            }
        }
    }
}
