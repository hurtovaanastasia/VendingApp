namespace FranchisorDesktop.Models
{
    public enum NotificationSeverity
    {
        Info = 0,
        Warning = 1,
        Critical = 2
    }

    public class NotificationItem
    {
        public NotificationSeverity Severity { get; set; }
        public string Message { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; } = DateTime.Now;

        public int Priority => Severity switch
        {
            NotificationSeverity.Critical => 2,
            NotificationSeverity.Warning => 1,
            _ => 0
        };

        public int DurationMs => Severity switch
        {
            NotificationSeverity.Critical => 10000,
            NotificationSeverity.Warning => 7000,
            _ => 5000
        };
    }
}
