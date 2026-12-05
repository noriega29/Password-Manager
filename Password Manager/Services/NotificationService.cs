using Microsoft.UI.Xaml.Controls;

namespace Password_Manager.Services
{
    public static class NotificationService
    {
        public static event Action<string, InfoBarSeverity>? NotificationRequested;

        public static void Show(string message, InfoBarSeverity severity)
        {
            NotificationRequested?.Invoke(message, severity);
        }
    }
}
