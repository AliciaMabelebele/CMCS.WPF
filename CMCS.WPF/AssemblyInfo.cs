using System.Windows;

namespace CMCS.WPF
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var db = Services.DatabaseService.Instance;
        }
    }
}