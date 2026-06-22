using FranchisorDesktop.Models;

namespace FranchisorDesktop.Controls
{
    public class ToastForm : Form
    {
        private readonly System.Windows.Forms.Timer _timer;

        public ToastForm(NotificationItem item)
        {
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            ShowInTaskbar = false;
            TopMost = true;
            Width = 380;
            Height = 90;

            var (backColor, foreColor, icon) = item.Severity switch
            {
                NotificationSeverity.Critical => (Color.FromArgb(220, 53, 69), Color.White, "❌"),
                NotificationSeverity.Warning => (Color.FromArgb(255, 193, 7), Color.Black, "⚠️"),
                _ => (Color.FromArgb(40, 167, 69), Color.White, "✓")
            };

            BackColor = backColor;

            var iconLabel = new Label
            {
                Text = icon,
                Font = new Font("Segoe UI Emoji", 18F),
                ForeColor = foreColor,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(10, 10),
                Size = new Size(40, 50)
            };

            var messageLabel = new Label
            {
                Text = item.Message,
                Font = new Font("Segoe UI", 10F),
                ForeColor = foreColor,
                AutoSize = false,
                Location = new Point(56, 10),
                Size = new Size(280, 50)
            };

            var closeButton = new Button
            {
                Text = "×",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                ForeColor = foreColor,
                BackColor = Color.Transparent,
                Size = new Size(28, 28),
                Location = new Point(Width - 36, 6),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            closeButton.FlatAppearance.BorderSize = 0;
            closeButton.Click += (_, _) => Close();

            Controls.Add(iconLabel);
            Controls.Add(messageLabel);
            Controls.Add(closeButton);

            if (item.Severity == NotificationSeverity.Critical)
            {
                var ackButton = new Button
                {
                    Text = "Понятно",
                    Font = new Font("Segoe UI", 9F),
                    Size = new Size(90, 26),
                    Location = new Point(Width - 100, Height - 34),
                    Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
                    BackColor = Color.White,
                    ForeColor = Color.FromArgb(220, 53, 69),
                    FlatStyle = FlatStyle.Flat
                };
                ackButton.FlatAppearance.BorderSize = 0;
                ackButton.Click += (_, _) => Close();
                Controls.Add(ackButton);
            }

            var workArea = Screen.PrimaryScreen!.WorkingArea;
            Location = new Point(workArea.Right - Width - 16, workArea.Bottom - Height - 16);

            _timer = new System.Windows.Forms.Timer { Interval = item.DurationMs };
            _timer.Tick += (_, _) => Close();
            _timer.Start();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _timer.Stop();
            _timer.Dispose();
            base.OnFormClosed(e);
        }
    }
}
