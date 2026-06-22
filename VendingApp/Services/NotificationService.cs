using FranchisorDesktop.Controls;
using FranchisorDesktop.Models;

namespace FranchisorDesktop.Services
{
    public static class NotificationService
    {
        private static readonly List<NotificationItem> _queue = new();
        private static readonly List<NotificationItem> _log = new();
        private static bool _showing;
        private static readonly string LogFilePath = Path.Combine(AppContext.BaseDirectory, "notifications.log");

        public static IReadOnlyList<NotificationItem> Log => _log;

        public static void Enqueue(NotificationSeverity severity, string message)
        {
            var item = new NotificationItem { Severity = severity, Message = message };
            _queue.Add(item);
            _log.Add(item);
            WriteToLogFile(item);
            _ = SendToServerAsync(item);
            TryShowNext();
        }

        private static void TryShowNext()
        {
            if (_showing || _queue.Count == 0)
                return;

            var item = _queue.OrderByDescending(n => n.Priority).First();
            _queue.Remove(item);
            _showing = true;

            var toast = new ToastForm(item);
            toast.FormClosed += (_, _) =>
            {
                _showing = false;
                TryShowNext();
            };
            toast.Show();
        }

        private static void WriteToLogFile(NotificationItem item)
        {
            try
            {
                File.AppendAllText(LogFilePath,
                    $"{item.Timestamp:yyyy-MM-dd HH:mm:ss} [{item.Severity}] {item.Message}{Environment.NewLine}");
            }
            catch
            {
                // журналирование не должно прерывать работу приложения
            }
        }

        private static async Task SendToServerAsync(NotificationItem item)
        {
            try
            {
                await ApiClient.SendNotificationLogAsync(item);
            }
            catch
            {
                // удалённый мониторинг опционален - недоступность сервера не критична
            }
        }
    }
}
