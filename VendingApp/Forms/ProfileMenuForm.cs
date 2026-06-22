using FranchisorDesktop.Models;

namespace FranchisorDesktop.Forms
{
    public class ProfileMenuForm : Form
    {
        public event Action? LogoutRequested;

        public ProfileMenuForm(User? user)
        {
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            ShowInTaskbar = false;
            Size = new Size(220, 170);
            BackColor = Color.White;

            var border = new Panel { Dock = DockStyle.Fill, Padding = new Padding(1), BackColor = Color.FromArgb(220, 220, 220) };
            var inner = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            border.Controls.Add(inner);

            var nameLabel = new Label
            {
                Text = user?.FullName ?? "Пользователь",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Location = new Point(16, 12),
                AutoSize = true
            };

            var roleLabel = new Label
            {
                Text = user?.RoleName ?? "",
                ForeColor = Color.Gray,
                Font = new Font("Segoe UI", 9F),
                Location = new Point(16, 34),
                AutoSize = true
            };

            var separator = new Panel
            {
                Location = new Point(0, 60),
                Size = new Size(220, 1),
                BackColor = Color.FromArgb(230, 230, 230)
            };

            var profileItem = CreateMenuItem("👤  Мой профиль", 70);
            var sessionsItem = CreateMenuItem("🔒  Мои сессии", 108);
            var logoutItem = CreateMenuItem("⏻  Выход", 146);

            profileItem.Click += (_, _) =>
            {
                Close();
                MessageBox.Show(
                    $"ФИО: {user?.FullName}\nРоль: {user?.RoleName}\nEmail: {user?.Email}\nЛогин: {user?.Login}",
                    "Мой профиль", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };

            sessionsItem.Click += (_, _) =>
            {
                Close();
                MessageBox.Show("Активная сессия: текущее устройство.\nДругих активных сессий не найдено.",
                    "Мои сессии", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };

            logoutItem.Click += (_, _) =>
            {
                Close();
                LogoutRequested?.Invoke();
            };

            inner.Controls.Add(nameLabel);
            inner.Controls.Add(roleLabel);
            inner.Controls.Add(separator);
            inner.Controls.Add(profileItem);
            inner.Controls.Add(sessionsItem);
            inner.Controls.Add(logoutItem);

            Controls.Add(border);
        }

        private Label CreateMenuItem(string text, int y)
        {
            var label = new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 10F),
                Location = new Point(16, y),
                Size = new Size(190, 30),
                TextAlign = ContentAlignment.MiddleLeft,
                Cursor = Cursors.Hand
            };
            label.MouseEnter += (_, _) => label.BackColor = Color.FromArgb(245, 245, 245);
            label.MouseLeave += (_, _) => label.BackColor = Color.White;
            return label;
        }

        protected override void OnDeactivate(EventArgs e)
        {
            base.OnDeactivate(e);
            Close();
        }

        protected override bool ShowWithoutActivation => false;
    }
}
