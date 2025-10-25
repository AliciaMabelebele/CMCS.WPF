using System.Windows;
using CMCS.WPF.Services;

namespace CMCS.WPF
{
    public partial class App : Application
    {
        private void Application_Startup(object sender, StartupEventArgs e)
        {
            // Initialize database on startup
            DatabaseService.Instance.InitializeDatabase();
        }
    }
}