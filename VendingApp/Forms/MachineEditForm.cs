using FranchisorDesktop.Models;
using FranchisorDesktop.Services;

namespace FranchisorDesktop.Forms
{
    public class MachineEditForm : Form
    {
        private readonly VendingMachine? _machine;

        private readonly TextBox _inventoryNumberBox;
        private readonly TextBox _serialNumberBox;
        private readonly TextBox _modelBox;
        private readonly TextBox _manufacturerBox;
        private readonly TextBox _locationBox;
        private readonly ComboBox _companyCombo;
        private readonly ComboBox _modemCombo;
        private readonly ComboBox _paymentTypeCombo;
        private readonly ComboBox _statusCombo;
        private readonly ComboBox _countryCombo;
        private readonly ComboBox _verifierCombo;
        private readonly DateTimePicker _manufactureDatePicker;
        private readonly DateTimePicker _commissioningDatePicker;
        private readonly DateTimePicker _lastVerificationDatePicker;
        private readonly DateTimePicker _nextMaintenanceDatePicker;
        private readonly DateTimePicker _inventoryDatePicker;
        private readonly NumericUpDown _verificationIntervalUpDown;
        private readonly NumericUpDown _resourceHoursUpDown;
        private readonly NumericUpDown _maintenanceTimeUpDown;
        private readonly Label _errorLabel;
        private readonly Button _saveButton;

        public MachineEditForm(VendingMachine? machine)
        {
            _machine = machine;

            Text = machine is null ? "Создание торгового автомата" : "Редактирование торгового автомата";
            Size = new Size(640, 680);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            var panel = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(16) };
            Controls.Add(panel);

            int leftX = 16, rightX = 330, controlWidth = 270, rowHeight = 50;
            int y = 10;

            _inventoryNumberBox = AddTextField(panel, "Название ТА (инв. номер) *", leftX, ref y, controlWidth);
            _serialNumberBox = AddTextField(panel, "Серийный номер *", rightX, ref y, controlWidth, sameRow: true);
            y += rowHeight;

            _modelBox = AddTextField(panel, "Модель *", leftX, ref y, controlWidth);
            _manufacturerBox = AddTextField(panel, "Производитель", rightX, ref y, controlWidth, sameRow: true);
            y += rowHeight;

            _locationBox = AddTextField(panel, "Адрес / место установки *", leftX, ref y, controlWidth + rightX - leftX);
            y += rowHeight;

            _companyCombo = AddComboField(panel, "Компания (франчайзи)", leftX, ref y, controlWidth);
            _modemCombo = AddComboField(panel, "Модем", rightX, ref y, controlWidth, sameRow: true);
            y += rowHeight;

            _paymentTypeCombo = AddComboField(panel, "Способ оплаты *", leftX, ref y, controlWidth);
            _statusCombo = AddComboField(panel, "Статус ТА *", rightX, ref y, controlWidth, sameRow: true);
            y += rowHeight;

            _countryCombo = AddComboField(panel, "Страна производства *", leftX, ref y, controlWidth);
            _verifierCombo = AddComboField(panel, "Последняя проверка (сотрудник)", rightX, ref y, controlWidth, sameRow: true);
            y += rowHeight;

            _manufactureDatePicker = AddDateField(panel, "Дата производства *", leftX, ref y, controlWidth);
            _commissioningDatePicker = AddDateField(panel, "В работе с (ввод в эксплуатацию) *", rightX, ref y, controlWidth, sameRow: true);
            y += rowHeight;

            _lastVerificationDatePicker = AddDateField(panel, "Дата последней проверки *", leftX, ref y, controlWidth);
            _nextMaintenanceDatePicker = AddDateField(panel, "Дата следующего ТО *", rightX, ref y, controlWidth, sameRow: true);
            y += rowHeight;

            _inventoryDatePicker = AddDateField(panel, "Дата инвентаризации *", leftX, ref y, controlWidth);
            _verificationIntervalUpDown = AddNumericField(panel, "Периодичность проверки, мес.", rightX, ref y, controlWidth, sameRow: true, min: 0, max: 60);
            y += rowHeight;

            _resourceHoursUpDown = AddNumericField(panel, "Ресурс, ч (> 0) *", leftX, ref y, controlWidth, min: 1, max: 1000000);
            _maintenanceTimeUpDown = AddNumericField(panel, "Время ТО, ч (1-20) *", rightX, ref y, controlWidth, sameRow: true, min: 1, max: 20);
            y += rowHeight;

            _errorLabel = new Label
            {
                ForeColor = Color.Red,
                Location = new Point(leftX, y),
                Size = new Size(controlWidth + rightX - leftX, 40),
                AutoSize = false
            };
            panel.Controls.Add(_errorLabel);
            y += 46;

            _saveButton = new Button
            {
                Text = "Сохранить",
                Location = new Point(leftX, y),
                Size = new Size(140, 36),
                BackColor = Color.FromArgb(13, 110, 253),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            _saveButton.FlatAppearance.BorderSize = 0;
            _saveButton.Click += SaveButton_Click;

            var cancelButton = new Button
            {
                Text = "Отмена",
                Location = new Point(leftX + 150, y),
                Size = new Size(140, 36),
                FlatStyle = FlatStyle.Flat
            };
            cancelButton.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };

            panel.Controls.Add(_saveButton);
            panel.Controls.Add(cancelButton);

            Load += MachineEditForm_Load;
        }

        private async void MachineEditForm_Load(object? sender, EventArgs e)
        {
            try
            {
                await LoadLookupsAsync();
                if (_machine is not null)
                    FillFromMachine(_machine);
                else
                    SetDefaults();
            }
            catch (Exception ex)
            {
                _errorLabel.Text = $"Не удалось загрузить справочники: {ex.Message}";
            }
        }

        private async Task LoadLookupsAsync()
        {
            await FillComboAsync(_companyCombo, "companies", allowEmpty: true);
            await FillComboAsync(_modemCombo, "modems", allowEmpty: true);
            await FillComboAsync(_paymentTypeCombo, "machine-payment-types", allowEmpty: false);
            await FillComboAsync(_statusCombo, "machine-statuses", allowEmpty: false);
            await FillComboAsync(_countryCombo, "countries", allowEmpty: false);
            await FillComboAsync(_verifierCombo, "users", allowEmpty: true);
        }

        private async Task FillComboAsync(ComboBox combo, string lookupName, bool allowEmpty)
        {
            combo.Items.Clear();
            if (allowEmpty)
                combo.Items.Add(new Lookup { Id = 0, Name = "— не указано —" });

            var items = await ApiClient.GetLookupAsync(lookupName);
            foreach (var item in items)
                combo.Items.Add(item);

            combo.DisplayMember = "Name";
            combo.ValueMember = "Id";
            if (combo.Items.Count > 0)
                combo.SelectedIndex = 0;
        }

        private void SetDefaults()
        {
            var today = DateTime.Today;
            _manufactureDatePicker.Value = today.AddYears(-1);
            _commissioningDatePicker.Value = today;
            _lastVerificationDatePicker.Value = today;
            _nextMaintenanceDatePicker.Value = today.AddMonths(1);
            _inventoryDatePicker.Value = today;
            _resourceHoursUpDown.Value = 50000;
            _maintenanceTimeUpDown.Value = 2;
            _verificationIntervalUpDown.Value = 12;
        }

        private void FillFromMachine(VendingMachine m)
        {
            _inventoryNumberBox.Text = m.InventoryNumber;
            _inventoryNumberBox.Enabled = false; // инвентарный номер не меняем при редактировании
            _serialNumberBox.Text = m.SerialNumber;
            _serialNumberBox.Enabled = false;
            _modelBox.Text = m.Model;
            _manufacturerBox.Text = m.Manufacturer ?? "";
            _locationBox.Text = m.Location;

            SelectLookup(_companyCombo, m.CompanyId);
            SelectLookup(_modemCombo, m.ModemId);
            SelectLookup(_paymentTypeCombo, m.PaymentTypeID);
            SelectLookup(_statusCombo, m.MachineStatusID);
            SelectLookup(_countryCombo, m.CountryID);
            SelectLookup(_verifierCombo, m.LastCheckedByUserID);

            _manufactureDatePicker.Value = m.ManufactureDate;
            _commissioningDatePicker.Value = m.DateOfCommissioning;
            _lastVerificationDatePicker.Value = m.LastVerificationDate;
            _nextMaintenanceDatePicker.Value = m.DateOfNextFixing;
            _inventoryDatePicker.Value = m.InventoryDate;
            _resourceHoursUpDown.Value = m.ResourceHours;
            _maintenanceTimeUpDown.Value = m.MaintenanceTimeHours;
            _verificationIntervalUpDown.Value = m.VerificationInterval ?? 0;
        }

        private static void SelectLookup(ComboBox combo, int? id)
        {
            foreach (Lookup item in combo.Items)
            {
                if (item.Id == (id ?? 0))
                {
                    combo.SelectedItem = item;
                    return;
                }
            }
        }

        private static int? GetSelectedId(ComboBox combo)
        {
            if (combo.SelectedItem is Lookup lookup)
                return lookup.Id == 0 ? null : lookup.Id;

            return null;
        }

        private async void SaveButton_Click(object? sender, EventArgs e)
        {
            _errorLabel.Text = string.Empty;

            if (string.IsNullOrWhiteSpace(_inventoryNumberBox.Text) ||
                string.IsNullOrWhiteSpace(_serialNumberBox.Text) ||
                string.IsNullOrWhiteSpace(_modelBox.Text) ||
                string.IsNullOrWhiteSpace(_locationBox.Text))
            {
                _errorLabel.Text = "Заполните все обязательные поля (отмечены *)";
                return;
            }

            var dto = new VendingMachineCreateDto
            {
                InventoryNumber = _inventoryNumberBox.Text.Trim(),
                SerialNumber = _serialNumberBox.Text.Trim(),
                Model = _modelBox.Text.Trim(),
                Manufacturer = string.IsNullOrWhiteSpace(_manufacturerBox.Text) ? null : _manufacturerBox.Text.Trim(),
                Location = _locationBox.Text.Trim(),
                CompanyId = GetSelectedId(_companyCombo),
                ModemId = GetSelectedId(_modemCombo),
                PaymentTypeID = GetSelectedId(_paymentTypeCombo) ?? 1,
                MachineStatusID = GetSelectedId(_statusCombo) ?? 1,
                CountryID = GetSelectedId(_countryCombo) ?? 1,
                LastCheckedByUserID = GetSelectedId(_verifierCombo),
                ManufactureDate = _manufactureDatePicker.Value.Date,
                DateOfCommissioning = _commissioningDatePicker.Value.Date,
                LastVerificationDate = _lastVerificationDatePicker.Value.Date,
                DateOfNextFixing = _nextMaintenanceDatePicker.Value.Date,
                InventoryDate = _inventoryDatePicker.Value.Date,
                ResourceHours = (int)_resourceHoursUpDown.Value,
                MaintenanceTimeHours = (int)_maintenanceTimeUpDown.Value,
                VerificationInterval = _verificationIntervalUpDown.Value == 0 ? null : (int)_verificationIntervalUpDown.Value,
                FullIncome = _machine?.FullIncome ?? 0
            };

            _saveButton.Enabled = false;
            try
            {
                var (success, error) = _machine is null
                    ? await ApiClient.CreateMachineAsync(dto)
                    : await ApiClient.UpdateMachineAsync(_machine.MachineId, dto);

                if (success)
                {
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    _errorLabel.Text = error ?? "Не удалось сохранить торговый автомат.";
                }
            }
            finally
            {
                _saveButton.Enabled = true;
            }
        }

        // ===== Хелперы построения формы =====

        private static TextBox AddTextField(Control parent, string label, int x, ref int y, int width, bool sameRow = false)
        {
            int top = sameRow ? y : y;
            parent.Controls.Add(new Label { Text = label, Location = new Point(x, top), AutoSize = true });
            var box = new TextBox { Location = new Point(x, top + 20), Size = new Size(width, 26) };
            parent.Controls.Add(box);
            return box;
        }

        private static ComboBox AddComboField(Control parent, string label, int x, ref int y, int width, bool sameRow = false)
        {
            int top = sameRow ? y : y;
            parent.Controls.Add(new Label { Text = label, Location = new Point(x, top), AutoSize = true });
            var combo = new ComboBox { Location = new Point(x, top + 20), Size = new Size(width, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            parent.Controls.Add(combo);
            return combo;
        }

        private static DateTimePicker AddDateField(Control parent, string label, int x, ref int y, int width, bool sameRow = false)
        {
            int top = sameRow ? y : y;
            parent.Controls.Add(new Label { Text = label, Location = new Point(x, top), AutoSize = true });
            var picker = new DateTimePicker { Location = new Point(x, top + 20), Size = new Size(width, 26), Format = DateTimePickerFormat.Short };
            parent.Controls.Add(picker);
            return picker;
        }

        private static NumericUpDown AddNumericField(Control parent, string label, int x, ref int y, int width, bool sameRow = false, int min = 0, int max = 100)
        {
            int top = sameRow ? y : y;
            parent.Controls.Add(new Label { Text = label, Location = new Point(x, top), AutoSize = true });
            var upDown = new NumericUpDown { Location = new Point(x, top + 20), Size = new Size(width, 26), Minimum = min, Maximum = max };
            parent.Controls.Add(upDown);
            return upDown;
        }
    }
}

