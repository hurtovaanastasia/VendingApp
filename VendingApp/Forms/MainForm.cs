using FranchisorDesktop.Forms.Panels;
using FranchisorDesktop.Services;

namespace FranchisorDesktop.Forms
{
    public class MainForm : Form
    {
        private const int SidebarExpandedWidth = 230;
        private const int SidebarCollapsedWidth = 60;

        private readonly Panel _sidebar;
        private readonly Panel _content;
        private readonly Label _breadcrumbLabel;
        private readonly Label _userNameLabel;
        private readonly Label _userRoleLabel;

        private readonly List<NavItem> _navItems = new();
        private bool _sidebarCollapsed;

        private HomePanel? _homePanel;
        private AdminMachinesPanel? _adminPanel;
        private MonitorPanel? _monitorPanel;

        public MainForm()
        {
            Text = "ООО Торговые Автоматы — Личный кабинет франчайзера";
            Size = new Size(1280, 800);
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(1024, 700);
            BackColor = Color.FromArgb(240, 240, 243);

            // ===== Header =====
            var header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 56,
                BackColor = Color.White
            };

            var logoLabel = new Label
            {
                Text = "Лого",
                Font = new Font("Segoe UI", 16F),
                AutoSize = true,
                Location = new Point(20, 12)
            };

            _userNameLabel = new Label
            {
                Text = SessionService.CurrentUser?.ShortName ?? "Пользователь",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleRight
            };

            _userRoleLabel = new Label
            {
                Text = SessionService.CurrentUser?.RoleName ?? "",
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.Gray,
                AutoSize = true
            };

            var dropdownArrow = new Label
            {
                Text = "▾",
                Font = new Font("Segoe UI", 12F),
                AutoSize = true
            };

            var userInfoPanel = new Panel
            {
                Size = new Size(220, 50),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Cursor = Cursors.Hand
            };
            userInfoPanel.Controls.Add(_userNameLabel);
            userInfoPanel.Controls.Add(_userRoleLabel);
            userInfoPanel.Controls.Add(dropdownArrow);

            void LayoutUserInfo()
            {
                dropdownArrow.Location = new Point(userInfoPanel.Width - 24, 14);
                _userNameLabel.Location = new Point(userInfoPanel.Width - 24 - _userNameLabel.Width - 8, 6);
                _userRoleLabel.Location = new Point(userInfoPanel.Width - 24 - _userRoleLabel.Width - 8, 26);
            }
            LayoutUserInfo();

            userInfoPanel.Location = new Point(header.Width - userInfoPanel.Width - 20, 4);
            header.Resize += (_, _) => userInfoPanel.Location = new Point(header.Width - userInfoPanel.Width - 20, 4);

            void ToggleProfileMenu(object? s, EventArgs e) => ShowProfileMenu(userInfoPanel);
            userInfoPanel.Click += ToggleProfileMenu;
            _userNameLabel.Click += ToggleProfileMenu;
            _userRoleLabel.Click += ToggleProfileMenu;
            dropdownArrow.Click += ToggleProfileMenu;

            header.Controls.Add(logoLabel);
            header.Controls.Add(userInfoPanel);

            // ===== Breadcrumb bar =====
            var breadcrumbBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 44,
                BackColor = Color.FromArgb(33, 37, 41)
            };

            var companyLabel = new Label
            {
                Text = "ООО Торговые Автоматы",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 10)
            };

            _breadcrumbLabel = new Label
            {
                Text = "Главная",
                ForeColor = Color.Gainsboro,
                Font = new Font("Segoe UI", 9F),
                AutoSize = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            breadcrumbBar.Resize += (_, _) =>
                _breadcrumbLabel.Location = new Point(breadcrumbBar.Width - _breadcrumbLabel.Width - 20, 16);

            breadcrumbBar.Controls.Add(companyLabel);
            breadcrumbBar.Controls.Add(_breadcrumbLabel);

            // ===== Sidebar =====
            _sidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = SidebarExpandedWidth,
                BackColor = Color.FromArgb(33, 37, 41)
            };

            var toggleButton = new Button
            {
                Text = "≡",
                Font = new Font("Segoe UI", 12F),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                BackColor = Color.FromArgb(52, 58, 64),
                Size = new Size(40, 36),
                Location = new Point(10, 8)
            };
            toggleButton.FlatAppearance.BorderSize = 0;
            toggleButton.Click += (_, _) => ToggleSidebar();
            _sidebar.Controls.Add(toggleButton);

            AddNavItem("🔍", "Главная", 60, () => ShowPanel(GetHomePanel(), "Главная"));
            AddNavItem("🖥", "Монитор ТА", 110, () => ShowPanel(GetMonitorPanel(), "Монитор ТА"));
            AddNavItem("⚙", "Администрирование торговых автоматов", 160,
                () => ShowPanel(GetAdminPanel(), "Администрирование / Торговые автоматы"));

            // ===== Content =====
            _content = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(240, 240, 243),
                Padding = new Padding(16)
            };

            Controls.Add(_content);
            Controls.Add(_sidebar);
            Controls.Add(breadcrumbBar);
            Controls.Add(header);

            SetActiveNav(0);
            ShowPanel(GetHomePanel(), "Главная");
        }

        private class NavItem
        {
            public Panel Panel { get; set; } = null!;
            public Label Icon { get; set; } = null!;
            public Label Text { get; set; } = null!;
        }

        private void AddNavItem(string icon, string text, int y, Action onClick)
        {
            var panel = new Panel
            {
                Location = new Point(0, y),
                Width = SidebarExpandedWidth,
                Height = 48,
                Cursor = Cursors.Hand,
                BackColor = Color.FromArgb(33, 37, 41)
            };

            var iconLabel = new Label
            {
                Text = icon,
                Font = new Font("Segoe UI", 13F),
                ForeColor = Color.White,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(8, 0),
                Size = new Size(44, 48)
            };

            var textLabel = new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.White,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                Location = new Point(56, 0),
                Size = new Size(SidebarExpandedWidth - 64, 48)
            };

            var item = new NavItem { Panel = panel, Icon = iconLabel, Text = textLabel };
            int index = _navItems.Count;

            void Click(object? s, EventArgs e)
            {
                SetActiveNav(index);
                onClick();
            }

            panel.Click += Click;
            iconLabel.Click += Click;
            textLabel.Click += Click;

            panel.Controls.Add(iconLabel);
            panel.Controls.Add(textLabel);
            _sidebar.Controls.Add(panel);
            _navItems.Add(item);
        }

        private void SetActiveNav(int activeIndex)
        {
            for (int i = 0; i < _navItems.Count; i++)
            {
                var color = i == activeIndex ? Color.FromArgb(13, 110, 253) : Color.FromArgb(33, 37, 41);
                _navItems[i].Panel.BackColor = color;
                _navItems[i].Icon.BackColor = color;
                _navItems[i].Text.BackColor = color;
            }
        }

        private void ToggleSidebar()
        {
            _sidebarCollapsed = !_sidebarCollapsed;
            _sidebar.Width = _sidebarCollapsed ? SidebarCollapsedWidth : SidebarExpandedWidth;

            foreach (var item in _navItems)
            {
                item.Panel.Width = _sidebar.Width;
                item.Text.Visible = !_sidebarCollapsed;
            }
        }

        private void ShowPanel(Control panel, string breadcrumb)
        {
            _content.Controls.Clear();
            panel.Dock = DockStyle.Fill;
            _content.Controls.Add(panel);
            _breadcrumbLabel.Text = breadcrumb;

            if (panel is IRefreshablePanel refreshable)
                _ = refreshable.RefreshDataAsync();
        }

        private HomePanel GetHomePanel() => _homePanel ??= new HomePanel();
        private AdminMachinesPanel GetAdminPanel() => _adminPanel ??= new AdminMachinesPanel();
        private MonitorPanel GetMonitorPanel() => _monitorPanel ??= new MonitorPanel();

        private void ShowProfileMenu(Control anchor)
        {
            var menu = new ProfileMenuForm(SessionService.CurrentUser);
            var screenPoint = anchor.PointToScreen(new Point(0, anchor.Height));
            menu.Location = new Point(screenPoint.X + anchor.Width - menu.Width, screenPoint.Y + 4);
            menu.LogoutRequested += () =>
            {
                SessionService.CurrentUser = null;
                Hide();
                using var login = new LoginForm();
                if (login.ShowDialog() == DialogResult.OK)
                {
                    _userNameLabel.Text = SessionService.CurrentUser?.ShortName ?? "Пользователь";
                    _userRoleLabel.Text = SessionService.CurrentUser?.RoleName ?? "";
                    Show();
                }
                else
                {
                    Close();
                }
            };
            menu.Show(this);
        }
    }

    public interface IRefreshablePanel
    {
        Task RefreshDataAsync();
    }
}
