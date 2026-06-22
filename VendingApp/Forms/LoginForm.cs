using FranchisorDesktop.Services;

namespace FranchisorDesktop.Forms
{
    public class LoginForm : Form
    {
        private readonly TextBox _loginBox;
        private readonly TextBox _passwordBox;
        private readonly Label _errorLabel;
        private readonly Button _loginButton;

        public LoginForm()
        {
            Text = "Вход в личный кабинет";
            Size = new Size(420, 360);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = Color.White;

            var titleLabel = new Label
            {
                Text = "ООО Торговые Автоматы",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(20, 30),
                Size = new Size(360, 40)
            };

            var subtitleLabel = new Label
            {
                Text = "Личный кабинет франчайзера",
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.Gray,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(20, 70),
                Size = new Size(360, 24)
            };

            var loginLabel = new Label
            {
                Text = "Логин",
                Location = new Point(40, 120),
                Size = new Size(340, 20)
            };

            _loginBox = new TextBox
            {
                Location = new Point(40, 142),
                Size = new Size(340, 28),
                Font = new Font("Segoe UI", 11F),
                Text = "admin"
            };

            var passwordLabel = new Label
            {
                Text = "Пароль",
                Location = new Point(40, 180),
                Size = new Size(340, 20)
            };

            _passwordBox = new TextBox
            {
                Location = new Point(40, 202),
                Size = new Size(340, 28),
                Font = new Font("Segoe UI", 11F),
                PasswordChar = '•',
                Text = "admin123"
            };

            _errorLabel = new Label
            {
                ForeColor = Color.Red,
                Location = new Point(40, 236),
                Size = new Size(340, 40),
                Text = string.Empty
            };

            _loginButton = new Button
            {
                Text = "Войти",
                Location = new Point(40, 280),
                Size = new Size(340, 36),
                BackColor = Color.FromArgb(13, 110, 253),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };
            _loginButton.FlatAppearance.BorderSize = 0;
            _loginButton.Click += LoginButton_Click;

            Controls.Add(titleLabel);
            Controls.Add(subtitleLabel);
            Controls.Add(loginLabel);
            Controls.Add(_loginBox);
            Controls.Add(passwordLabel);
            Controls.Add(_passwordBox);
            Controls.Add(_errorLabel);
            Controls.Add(_loginButton);

            AcceptButton = _loginButton;
        }

        private async void LoginButton_Click(object? sender, EventArgs e)
        {
            _errorLabel.Text = string.Empty;
            var login = _loginBox.Text.Trim();
            var password = _passwordBox.Text;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                _errorLabel.Text = "Введите логин и пароль";
                return;
            }

            _loginButton.Enabled = false;
            _loginButton.Text = "Вход...";

            try
            {
                var user = await ApiClient.LoginAsync(login, password);
                if (user is null)
                {
                    _errorLabel.Text = "Неверный логин или пароль";
                    return;
                }

                SessionService.CurrentUser = user;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                _errorLabel.Text = $"Не удалось подключиться к серверу: {ex.Message}";
            }
            finally
            {
                _loginButton.Enabled = true;
                _loginButton.Text = "Войти";
            }
        }
    }
}
