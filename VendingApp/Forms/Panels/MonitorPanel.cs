using FranchisorDesktop.Models;
using FranchisorDesktop.Services;

namespace FranchisorDesktop.Forms.Panels
{
    public class MonitorPanel : UserControl, IRefreshablePanel
    {
        // Дополнительные статусы: иконка + описание + критичность
        private static readonly (string Icon, string Description, NotificationSeverity Severity)[] AdditionalStatusDefs =
        {
            ("🌐!", "Нет соединения с сетью", NotificationSeverity.Critical),
            ("⚙️!", "Ошибка оборудования", NotificationSeverity.Critical),
            ("☕⏰", "Требуется чистка/обслуживание", NotificationSeverity.Warning),
            ("🕐⏰", "Просрочена проверка ТА", NotificationSeverity.Warning),
            ("🚚⏰", "Требуется выезд техника", NotificationSeverity.Warning),
            ("🛒⏰", "Заканчивается товар", NotificationSeverity.Warning),
            ("📥⏰", "Требуется инкассация", NotificationSeverity.Info),
        };

        private static readonly string[] ConnectionTypes = { "MDB", "EXE PH", "EXE ST", "Аналог" };

        private readonly Dictionary<int, Button> _statusButtons = new();
        private readonly Dictionary<string, Button> _connectionButtons = new();
        private readonly Dictionary<string, Button> _additionalButtons = new();
        private readonly ComboBox _sortCombo;

        private readonly DataGridView _grid;
        private readonly Label _noResultsLabel;
        private readonly Label _totalsLabel;
        private readonly Label _moneyLabel;
        private readonly Label _updatedLabel;

        private List<MonitorRow> _rows = new();

        public MonitorPanel()
        {
            Dock = DockStyle.Fill;
            BackColor = Color.Transparent;

            var titleLabel = new Label
            {
                Text = "Монитор торговых автоматов",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(0, 0)
            };
            Controls.Add(titleLabel);

            _updatedLabel = new Label
            {
                Text = "",
                ForeColor = Color.Gray,
                Font = new Font("Segoe UI", 8.5F),
                AutoSize = true,
                Location = new Point(0, 30)
            };
            Controls.Add(_updatedLabel);

            int y = 56;

            // ===== Общее состояние =====
            Controls.Add(new Label { Text = "Общее состояние", Font = new Font("Segoe UI", 9F, FontStyle.Bold), Location = new Point(0, y), AutoSize = true });
            var stateColors = new (int MachineStatusID, string Name, Color Color)[]
            {
                (1, "Работает", Color.FromArgb(40, 167, 69)),
                (2, "Вышел из строя", Color.FromArgb(220, 53, 69)),
                (3, "В ремонте/на обслуживании", Color.FromArgb(13, 110, 253))
            };
            int sx = 0;
            foreach (var (id, name, color) in stateColors)
            {
                var btn = CreateToggleButton("●", 40);
                btn.ForeColor = color;
                btn.Font = new Font("Segoe UI", 14F);
                var tip = new ToolTip();
                tip.SetToolTip(btn, name);
                btn.Location = new Point(sx, y + 22);
                sx += 48;
                _statusButtons[id] = btn;
                Controls.Add(btn);
            }

            // ===== Подключение =====
            int connX = 220;
            Controls.Add(new Label { Text = "Подключение", Font = new Font("Segoe UI", 9F, FontStyle.Bold), Location = new Point(connX, y), AutoSize = true });
            foreach (var conn in ConnectionTypes)
            {
                var btn = CreateToggleButton(conn, 70);
                btn.Location = new Point(connX, y + 22);
                connX += 76;
                _connectionButtons[conn] = btn;
                Controls.Add(btn);
            }

            // ===== Дополнительные статусы =====
            int addX = 560;
            Controls.Add(new Label { Text = "Дополнительные статусы", Font = new Font("Segoe UI", 9F, FontStyle.Bold), Location = new Point(addX, y), AutoSize = true });
            foreach (var def in AdditionalStatusDefs)
            {
                var btn = CreateToggleButton(def.Icon, 42);
                btn.Font = new Font("Segoe UI Emoji", 10F);
                var tip = new ToolTip();
                tip.SetToolTip(btn, def.Description);
                btn.Location = new Point(addX, y + 22);
                addX += 48;
                _additionalButtons[def.Icon] = btn;
                Controls.Add(btn);
            }

            // ===== Сортировка =====
            Controls.Add(new Label { Text = "Сортировка", Font = new Font("Segoe UI", 9F, FontStyle.Bold), Location = new Point(920, y), AutoSize = true });
            _sortCombo = new ComboBox { Location = new Point(920, y + 22), Size = new Size(170, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            _sortCombo.Items.AddRange(new object[] { "По состоянию ТА", "По названию", "По загрузке", "По денежным средствам" });
            _sortCombo.SelectedIndex = 0;
            _sortCombo.SelectedIndexChanged += (_, _) => RenderRows();
            Controls.Add(_sortCombo);

            y += 60;

            var applyButton = new Button
            {
                Text = "Применить",
                Location = new Point(0, y),
                Size = new Size(120, 32),
                BackColor = Color.FromArgb(13, 110, 253),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            applyButton.FlatAppearance.BorderSize = 0;
            applyButton.Click += (_, _) => RenderRows();

            var clearButton = new Button
            {
                Text = "Очистить",
                Location = new Point(130, y),
                Size = new Size(110, 32),
                FlatStyle = FlatStyle.Flat
            };
            clearButton.Click += (_, _) =>
            {
                foreach (var b in _statusButtons.Values) SetToggle(b, false);
                foreach (var b in _connectionButtons.Values) SetToggle(b, false);
                foreach (var b in _additionalButtons.Values) SetToggle(b, false);
                RenderRows();
            };

            Controls.Add(applyButton);
            Controls.Add(clearButton);

            y += 44;

            _totalsLabel = new Label { Text = "Итого автоматов: 0", Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Location = new Point(0, y), AutoSize = true };
            _moneyLabel = new Label { Text = "Денег в автоматах: 0 р.", Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Location = new Point(280, y), AutoSize = true };
            Controls.Add(_totalsLabel);
            Controls.Add(_moneyLabel);

            y += 32;

            _noResultsLabel = new Label
            {
                Text = "Нет активных торговых автоматов, соответствующих заданному фильтру",
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.Gray,
                AutoSize = true,
                Location = new Point(0, y + 20),
                Visible = false
            };
            Controls.Add(_noResultsLabel);

            _grid = new DataGridView
            {
                Location = new Point(0, y),
                Size = new Size(1180, 480),
                Anchor = AnchorStyles.Top | AnchorStyles.Left,
                AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                RowHeadersVisible = false,
                AlternatingRowsDefaultCellStyle = { BackColor = Color.FromArgb(245, 247, 250) },
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None
            };
            _grid.Columns.Add("Num", "№");
            _grid.Columns.Add("Machine", "ТП (торговый автомат)");
            _grid.Columns.Add("Connection", "Связь");
            _grid.Columns.Add("Load", "Загрузка");
            _grid.Columns.Add("Cash", "Денежные средства");
            _grid.Columns.Add("Events", "События");
            _grid.Columns.Add("Equipment", "Оборудование");
            _grid.Columns.Add("Info", "Информация");
            _grid.Columns.Add("Extra", "Доп.");

            _grid.Columns["Num"]!.FillWeight = 30;
            _grid.Columns["Machine"]!.FillWeight = 220;
            _grid.Columns["Connection"]!.FillWeight = 70;
            _grid.Columns["Load"]!.FillWeight = 70;
            _grid.Columns["Cash"]!.FillWeight = 140;
            _grid.Columns["Events"]!.FillWeight = 100;
            _grid.Columns["Equipment"]!.FillWeight = 110;
            _grid.Columns["Info"]!.FillWeight = 90;
            _grid.Columns["Extra"]!.FillWeight = 110;

            _grid.Columns["Machine"]!.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            _grid.Columns["Cash"]!.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            _grid.Columns["Info"]!.DefaultCellStyle.WrapMode = DataGridViewTriState.True;

            Controls.Add(_grid);

            int gridTop = y;
            Resize += (_, _) =>
            {
                _grid.Width = Math.Max(200, ClientSize.Width - _grid.Left);
                _grid.Height = Math.Max(200, ClientSize.Height - gridTop);
            };
        }

        private class MonitorRow
        {
            public VendingMachine Machine = null!;
            public string ConnectionType = "";
            public int LoadPercent;
            public decimal CashBills;
            public int BillCount;
            public decimal CashCoins;
            public int CoinCount;
            public string LastEvent = "";
            public List<string> AdditionalIcons = new();
            public int InfoA;
            public int InfoB;
        }

        private Button CreateToggleButton(string text, int width)
        {
            var btn = new Button
            {
                Text = text,
                Size = new Size(width, 32),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                Font = new Font("Segoe UI", 9F)
            };
            btn.FlatAppearance.BorderColor = Color.Gainsboro;
            btn.FlatAppearance.BorderSize = 1;
            btn.Click += (_, _) => SetToggle(btn, btn.Tag is not "on");
            return btn;
        }

        private static void SetToggle(Button btn, bool on)
        {
            if (on)
            {
                btn.Tag = "on";
                btn.BackColor = Color.FromArgb(222, 235, 255);
                btn.FlatAppearance.BorderColor = Color.FromArgb(13, 110, 253);
            }
            else
            {
                btn.Tag = "off";
                btn.BackColor = Color.White;
                btn.FlatAppearance.BorderColor = Color.Gainsboro;
            }
        }

        public async Task RefreshDataAsync()
        {
            try
            {
                var machines = await ApiClient.GetMachinesAsync();
                var random = new Random();
                _rows = machines.Select(m => GenerateRow(m, random)).ToList();
                _updatedLabel.Text = $"данные актуальны на {DateTime.Now:HH:mm:ss}";
                RaiseNotificationsForRows(_rows);
                RenderRows();
            }
            catch (Exception ex)
            {
                _noResultsLabel.Text = $"Ошибка загрузки данных: {ex.Message}";
                _noResultsLabel.Visible = true;
                _grid.Visible = false;
            }
        }

        private static MonitorRow GenerateRow(VendingMachine machine, Random random)
        {
            var row = new MonitorRow
            {
                Machine = machine,
                ConnectionType = ConnectionTypes[random.Next(ConnectionTypes.Length)],
                LoadPercent = random.Next(0, 101),
                CashBills = random.Next(0, 25) * 500,
                BillCount = 0,
                CashCoins = random.Next(0, 300) * 10,
                CoinCount = 0,
                InfoA = random.Next(0, 300),
                InfoB = random.Next(300, 500)
            };
            row.BillCount = row.CashBills == 0 ? 0 : (int)(row.CashBills / 500);
            row.CoinCount = row.CashCoins == 0 ? 0 : (int)(row.CashCoins / 10);

            int minutesAgo = random.Next(1, 4000);
            row.LastEvent = minutesAgo < 60 ? $"{minutesAgo} мин. назад"
                : minutesAgo < 1440 ? $"{minutesAgo / 60} ч. назад"
                : $"{minutesAgo / 1440} дн. назад";

            int extraCount = random.Next(0, 3);
            var shuffled = AdditionalStatusDefs.OrderBy(_ => random.Next()).ToList();
            for (int i = 0; i < extraCount; i++)
                row.AdditionalIcons.Add(shuffled[i].Icon);

            return row;
        }

        private void RaiseNotificationsForRows(List<MonitorRow> rows)
        {
            foreach (var row in rows)
            {
                foreach (var icon in row.AdditionalIcons)
                {
                    var def = AdditionalStatusDefs.First(d => d.Icon == icon);
                    NotificationService.Enqueue(def.Severity, $"ТА «{row.Machine.InventoryNumber}»: {def.Description}");
                }
            }
        }

        private void RenderRows()
        {
            var selectedStatuses = _statusButtons.Where(kv => kv.Value.Tag is "on").Select(kv => kv.Key).ToHashSet();
            var selectedConnections = _connectionButtons.Where(kv => kv.Value.Tag is "on").Select(kv => kv.Key).ToHashSet();
            var selectedAdditional = _additionalButtons.Where(kv => kv.Value.Tag is "on").Select(kv => kv.Key).ToHashSet();

            var filtered = _rows.Where(r =>
                (selectedStatuses.Count == 0 || selectedStatuses.Contains(r.Machine.MachineStatusID)) &&
                (selectedConnections.Count == 0 || selectedConnections.Contains(r.ConnectionType)) &&
                (selectedAdditional.Count == 0 || r.AdditionalIcons.Any(selectedAdditional.Contains)));

            filtered = _sortCombo.SelectedIndex switch
            {
                1 => filtered.OrderBy(r => r.Machine.InventoryNumber),
                2 => filtered.OrderByDescending(r => r.LoadPercent),
                3 => filtered.OrderByDescending(r => r.CashBills + r.CashCoins),
                _ => filtered.OrderBy(r => r.Machine.MachineStatusID)
            };

            var list = filtered.ToList();

            int total = list.Count;
            int working = list.Count(r => r.Machine.MachineStatusID == 1);
            int broken = list.Count(r => r.Machine.MachineStatusID == 2);
            int maintenance = list.Count(r => r.Machine.MachineStatusID == 3);
            decimal money = list.Sum(r => r.CashBills + r.CashCoins);

            _totalsLabel.Text = $"Итого автоматов: {total} ({working}/{broken}/{maintenance})";
            _moneyLabel.Text = $"Денег в автоматах: {money:N0} р.";

            _grid.Rows.Clear();

            if (list.Count == 0)
            {
                _noResultsLabel.Text = "Нет активных торговых автоматов, соответствующих заданному фильтру";
                _noResultsLabel.Visible = true;
                _grid.Visible = false;
                return;
            }

            _noResultsLabel.Visible = false;
            _grid.Visible = true;

            int n = 1;
            foreach (var row in list)
            {
                var statusDot = row.Machine.MachineStatusID switch
                {
                    1 => "🟢",
                    2 => "🔴",
                    _ => "🔵"
                };

                string machineCell = $"{statusDot} {row.Machine.InventoryNumber}\n{row.Machine.Model}\n{row.Machine.Location}";
                string cashCell = $"💵 {row.CashBills:N0} р. ({row.BillCount} купюр)\n🪙 {row.CashCoins:N0} р. ({row.CoinCount} монет)";
                string infoCell = $"📄 🔍\n{row.InfoA}/{row.InfoB}";
                string extraCell = row.AdditionalIcons.Count == 0 ? "—" : string.Join("  ", row.AdditionalIcons);

                int idx = _grid.Rows.Add(n, machineCell, row.ConnectionType, $"{row.LoadPercent}%", cashCell, row.LastEvent, "🖥 💳 📶", infoCell, extraCell);
                _grid.Rows[idx].DefaultCellStyle.Font = new Font("Segoe UI", 9F);
                n++;
            }
        }
    }
}

