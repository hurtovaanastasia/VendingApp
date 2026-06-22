using FranchisorDesktop.Models;
using FranchisorDesktop.Services;

namespace FranchisorDesktop.Forms.Panels
{
    public class AdminMachinesPanel : UserControl, IRefreshablePanel
    {
        private readonly TextBox _filterBox;
        private readonly ComboBox _pageSizeCombo;
        private readonly CheckBox _groupByFranchiseeCheck;
        private readonly DataGridView _grid;
        private readonly Label _totalLabel;
        private readonly Button _prevButton;
        private readonly Button _nextButton;
        private readonly Label _pageLabel;
        private readonly Panel _gridContainer;

        private List<VendingMachine> _allMachines = new();
        private int _currentPage = 1;

        public AdminMachinesPanel()
        {
            Dock = DockStyle.Fill;
            BackColor = Color.Transparent;

            var titleLabel = new Label
            {
                Text = "Торговые автоматы",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(0, 0)
            };
            Controls.Add(titleLabel);

            // ===== Панель фильтров =====
            var filterPanel = new Panel { Location = new Point(0, 40), Size = new Size(1100, 36) };

            var filterLabel = new Label { Text = "Название/инв. номер:", AutoSize = true, Location = new Point(0, 8) };
            _filterBox = new TextBox { Location = new Point(150, 4), Size = new Size(220, 26) };
            _filterBox.TextChanged += (_, _) => { _currentPage = 1; ApplyFilterAndRender(); };

            var pageSizeLabel = new Label { Text = "Строк на странице:", AutoSize = true, Location = new Point(400, 8) };
            _pageSizeCombo = new ComboBox { Location = new Point(540, 4), Size = new Size(70, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            _pageSizeCombo.Items.AddRange(new object[] { 5, 10, 25, 50 });
            _pageSizeCombo.SelectedIndex = 1;
            _pageSizeCombo.SelectedIndexChanged += (_, _) => { _currentPage = 1; ApplyFilterAndRender(); };

            _groupByFranchiseeCheck = new CheckBox { Text = "Группировать по франчайзи", AutoSize = true, Location = new Point(630, 8) };
            _groupByFranchiseeCheck.CheckedChanged += (_, _) => ApplyFilterAndRender();

            var addButton = new Button
            {
                Text = "+ Добавить ТА",
                Location = new Point(900, 2),
                Size = new Size(140, 30),
                BackColor = Color.FromArgb(13, 110, 253),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            addButton.FlatAppearance.BorderSize = 0;
            addButton.Click += async (_, _) => await OpenEditFormAsync(null);

            filterPanel.Controls.Add(filterLabel);
            filterPanel.Controls.Add(_filterBox);
            filterPanel.Controls.Add(pageSizeLabel);
            filterPanel.Controls.Add(_pageSizeCombo);
            filterPanel.Controls.Add(_groupByFranchiseeCheck);
            filterPanel.Controls.Add(addButton);
            Controls.Add(filterPanel);

            // ===== Таблица =====
            _gridContainer = new Panel
            {
                Location = new Point(0, 84),
                Size = new Size(1100, 540),
                Anchor = AnchorStyles.Top | AnchorStyles.Left,
                AutoScroll = true
            };

            _grid = CreateGrid();
            _gridContainer.Controls.Add(_grid);
            Controls.Add(_gridContainer);

            // ===== Низ: итог и пагинация =====
            var footerPanel = new Panel
            {
                Location = new Point(0, 632),
                Size = new Size(1100, 30),
                Anchor = AnchorStyles.Top | AnchorStyles.Left
            };

            _totalLabel = new Label { Text = "", AutoSize = true, Location = new Point(0, 6) };

            _prevButton = new Button { Text = "◀ Назад", Size = new Size(90, 28), Anchor = AnchorStyles.Bottom | AnchorStyles.Right };
            _nextButton = new Button { Text = "Вперёд ▶", Size = new Size(90, 28), Anchor = AnchorStyles.Bottom | AnchorStyles.Right };
            _pageLabel = new Label { AutoSize = true, Anchor = AnchorStyles.Bottom | AnchorStyles.Right, TextAlign = ContentAlignment.MiddleCenter };

            _prevButton.Click += (_, _) => { if (_currentPage > 1) { _currentPage--; RenderFlat(_filteredCache); } };
            _nextButton.Click += (_, _) => { _currentPage++; RenderFlat(_filteredCache); };

            void LayoutFooter()
            {
                _nextButton.Location = new Point(footerPanel.Width - _nextButton.Width, 0);
                _pageLabel.Location = new Point(footerPanel.Width - _nextButton.Width - 110, 5);
                _prevButton.Location = new Point(footerPanel.Width - _nextButton.Width - 110 - _prevButton.Width - 8, 0);
            }
            footerPanel.Resize += (_, _) => LayoutFooter();

            footerPanel.Controls.Add(_totalLabel);
            footerPanel.Controls.Add(_prevButton);
            footerPanel.Controls.Add(_nextButton);
            footerPanel.Controls.Add(_pageLabel);
            Controls.Add(footerPanel);

            LayoutFooter();

            Resize += (_, _) =>
            {
                _gridContainer.Width = Math.Max(200, ClientSize.Width - _gridContainer.Left);
                _gridContainer.Height = Math.Max(200, ClientSize.Height - _gridContainer.Top - 40);
                _grid.Width = _gridContainer.Width;

                footerPanel.Width = Math.Max(200, ClientSize.Width - footerPanel.Left);
                footerPanel.Top = _gridContainer.Top + _gridContainer.Height + 6;
                LayoutFooter();
            };
        }

        private List<VendingMachine> _filteredCache = new();

        private DataGridView CreateGrid()
        {
            var grid = new DataGridView
            {
                Dock = DockStyle.Top,
                AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AlternatingRowsDefaultCellStyle = { BackColor = Color.FromArgb(245, 247, 250) },
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None
            };

            grid.Columns.Add("MachineId", "ID");
            grid.Columns.Add("InventoryNumber", "Название ТА");
            grid.Columns.Add("Model", "Модель");
            grid.Columns.Add("CompanyName", "Компания (франчайзи)");
            grid.Columns.Add("ModemNumber", "Модем");
            grid.Columns.Add("Location", "Адрес / место");
            grid.Columns.Add("DateOfCommissioning", "В работе с");

            var editCol = new DataGridViewButtonColumn { Name = "Edit", HeaderText = "✏", Text = "Изм.", UseColumnTextForButtonValue = true, Width = 60 };
            var deleteCol = new DataGridViewButtonColumn { Name = "Delete", HeaderText = "🗑", Text = "Удалить", UseColumnTextForButtonValue = true, Width = 75 };
            var unbindCol = new DataGridViewButtonColumn { Name = "Unbind", HeaderText = "🔌", Text = "Отвязать модем", UseColumnTextForButtonValue = true, Width = 120 };
            grid.Columns.Add(editCol);
            grid.Columns.Add(deleteCol);
            grid.Columns.Add(unbindCol);

            grid.Columns["MachineId"]!.FillWeight = 40;
            grid.Columns["InventoryNumber"]!.FillWeight = 100;
            grid.Columns["Model"]!.FillWeight = 140;
            grid.Columns["CompanyName"]!.FillWeight = 140;
            grid.Columns["ModemNumber"]!.FillWeight = 80;
            grid.Columns["Location"]!.FillWeight = 200;
            grid.Columns["DateOfCommissioning"]!.FillWeight = 90;
            editCol.FillWeight = 60;
            deleteCol.FillWeight = 75;
            unbindCol.FillWeight = 120;

            grid.CellClick += Grid_CellClick;

            return grid;
        }

        public async Task RefreshDataAsync()
        {
            try
            {
                _allMachines = await ApiClient.GetMachinesAsync();
                _currentPage = 1;
                ApplyFilterAndRender();
            }
            catch (Exception ex)
            {
                _totalLabel.Text = $"Ошибка загрузки: {ex.Message}";
            }
        }

        private void ApplyFilterAndRender()
        {
            var filter = _filterBox.Text.Trim();
            _filteredCache = _allMachines
                .Where(m => string.IsNullOrEmpty(filter)
                            || m.InventoryNumber.Contains(filter, StringComparison.OrdinalIgnoreCase)
                            || m.Model.Contains(filter, StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (_groupByFranchiseeCheck.Checked)
                RenderGrouped(_filteredCache);
            else
                RenderFlat(_filteredCache);
        }

        private int PageSize => (int)_pageSizeCombo.SelectedItem!;

        private void RenderFlat(List<VendingMachine> data)
        {
            _gridContainer.Controls.Clear();
            _gridContainer.Controls.Add(_grid);

            int totalPages = Math.Max(1, (int)Math.Ceiling(data.Count / (double)PageSize));
            _currentPage = Math.Clamp(_currentPage, 1, totalPages);

            var pageData = data.Skip((_currentPage - 1) * PageSize).Take(PageSize).ToList();
            FillGrid(_grid, pageData);

            int shownFrom = data.Count == 0 ? 0 : (_currentPage - 1) * PageSize + 1;
            int shownTo = Math.Min(_currentPage * PageSize, data.Count);
            _totalLabel.Text = $"Показано {shownFrom}-{shownTo} из {data.Count}";
            _pageLabel.Text = $"Стр. {_currentPage} из {totalPages}";

            _prevButton.Visible = true;
            _nextButton.Visible = true;
            _prevButton.Enabled = _currentPage > 1;
            _nextButton.Enabled = _currentPage < totalPages;
        }

        private void RenderGrouped(List<VendingMachine> data)
        {
            _gridContainer.Controls.Clear();
            _prevButton.Visible = false;
            _nextButton.Visible = false;
            _pageLabel.Text = "";
            _totalLabel.Text = $"Всего автоматов: {data.Count}";

            int y = 0;
            foreach (var group in data.GroupBy(m => m.CompanyName ?? "Без франчайзи").OrderBy(g => g.Key))
            {
                var groupLabel = new Label
                {
                    Text = $"📁 {group.Key}  ({group.Count()})",
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    AutoSize = true,
                    Location = new Point(4, y + 6)
                };
                _gridContainer.Controls.Add(groupLabel);
                y += 34;

                var grid = CreateGrid();
                grid.Location = new Point(0, y);
                grid.Dock = DockStyle.None;
                grid.Width = _gridContainer.Width - 24;
                FillGrid(grid, group.ToList());
                _gridContainer.Controls.Add(grid);

                y += grid.ColumnHeadersHeight + group.Count() * 30 + 20;
            }
        }

        private void FillGrid(DataGridView grid, List<VendingMachine> machines)
        {
            grid.Rows.Clear();
            grid.Tag = machines;

            foreach (var m in machines)
            {
                int rowIndex = grid.Rows.Add(
                    m.MachineId,
                    m.InventoryNumber,
                    m.Model,
                    m.CompanyName ?? "—",
                    m.ModemId is null ? "-1" : (m.ModemNumber ?? "—"),
                    m.Location,
                    m.DateOfCommissioning.ToString("dd.MM.yyyy"));

                grid.Rows[rowIndex].Tag = m;
            }
        }

        private async void Grid_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || sender is not DataGridView grid)
                return;

            if (grid.Rows[e.RowIndex].Tag is not VendingMachine machine)
                return;

            var columnName = grid.Columns[e.ColumnIndex].Name;

            switch (columnName)
            {
                case "Edit":
                    await OpenEditFormAsync(machine);
                    break;

                case "Delete":
                    if (MessageBox.Show(
                            $"Удалить торговый автомат «{machine.InventoryNumber}» ({machine.Model})?",
                            "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                    {
                        if (await ApiClient.DeleteMachineAsync(machine.MachineId))
                        {
                            NotificationService.Enqueue(NotificationSeverity.Info, $"ТА «{machine.InventoryNumber}» удалён из системы.");
                            await RefreshDataAsync();
                        }
                        else
                        {
                            MessageBox.Show("Не удалось удалить торговый автомат.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    break;

                case "Unbind":
                    if (machine.ModemId is null)
                    {
                        MessageBox.Show("Модем уже отвязан от данного ТА.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        break;
                    }

                    if (MessageBox.Show(
                            $"Отвязать модем «{machine.ModemNumber}» от ТА «{machine.InventoryNumber}»?",
                            "Подтверждение отвязки модема", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        if (await ApiClient.UnbindModemAsync(machine.MachineId))
                        {
                            NotificationService.Enqueue(NotificationSeverity.Warning, $"Модем отвязан от ТА «{machine.InventoryNumber}». Поле модема = -1.");
                            await RefreshDataAsync();
                        }
                        else
                        {
                            MessageBox.Show("Не удалось отвязать модем.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    break;
            }
        }

        private async Task OpenEditFormAsync(VendingMachine? machine)
        {
            using var form = new MachineEditForm(machine);
            if (form.ShowDialog() == DialogResult.OK)
            {
                NotificationService.Enqueue(NotificationSeverity.Info,
                    machine is null ? "Новый торговый автомат успешно добавлен." : $"ТА «{machine.InventoryNumber}» обновлён.");
                await RefreshDataAsync();
            }
        }
    }
}

