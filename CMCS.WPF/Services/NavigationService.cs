using System.Windows;

namespace CMCS.WPF.Services
{
    public class NavigationService
    {
        private static NavigationService? _instance;
        private static readonly object _lock = new object();

        public Window? CurrentWindow { get; private set; }

        private NavigationService() { }

        public static NavigationService Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                        {
                            _instance = new NavigationService();
                        }
                    }
                }
                return _instance;
            }
        }

        public void NavigateTo<T>() where T : Window, new()
        {
            var newWindow = new T();
            NavigateTo(newWindow);
        }

        public void NavigateTo(Window newWindow)
        {
            if (CurrentWindow != null && CurrentWindow != newWindow)
            {
                CurrentWindow.Close();
            }

            CurrentWindow = newWindow;
            newWindow.Show();
        }

        public void ShowDialog<T>() where T : Window, new()
        {
            var dialog = new T();
            dialog.ShowDialog();
        }

        public void ShowDialog(Window dialog)
        {
            dialog.ShowDialog();
        }
    }
}