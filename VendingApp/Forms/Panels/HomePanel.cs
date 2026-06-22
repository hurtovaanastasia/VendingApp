using System.Windows.Forms.DataVisualization.Charting;
using FranchisorDesktop.Services;

namespace FranchisorDesktop.Forms.Panels
{
    public class HomePanel : UserControl, IRefreshablePanel
    {
        private readonly Label _titleLabel;
        private readonly Chart _efficiencyChart;
        private readonly Label _efficiencyLabel;
        private readonly Chart _stateChart;
        private readonly Label _stateCenterLabel;
        private readonly Label _summaryLabel;
        private readonly Chart _salesChart;
        private readonly Button _bySumButton;
        private readonly Button _byCountButton;
        private List<Models.SalesDynamicsPoint> _salesData = new();

        public HomePanel()
        {
            Dock = DockStyle.Fill;
            AutoScroll = true;
            BackColor = Color.Transparent;

            _titleLabel = new Label
            {
                Text = "Личный кабинет. Главная",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(0, 0)
            };
            Controls.Add(_titleLabel);

            // ===== Блок "Эффективность сети" =====
            var effBox = CreateCard("Эффективность сети", 0, 50, 360, 240);
            _efficiencyChart = CreateDoughnutChart();
            _efficiencyChart.Location = new Point(20, 40);
            _efficiencyChart.Size = new Size(320, 150);
            _efficiencyLabel = new Label
            {
                Text = "Работающих автоматов - 0%",
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.Gray,
                TextAlign = ContentAlignment.MiddleCenter,
                AutoSize = false,
                Location = new Point(20, 195),
                Size = new Size(320, 24)
            };
            effBox.Controls.Add(_efficiencyChart);
            effBox.Controls.Add(_efficiencyLabel);
            Controls.Add(effBox);

            // ===== Блок "Состояние сети" =====
            var stateBox = CreateCard("Состояние сети", 372, 50, 360, 240);
            _stateChart = CreateDoughnutChart();
            _stateChart.Location = new Point(20, 40);
            _stateChart.Size = new Size(320, 180);
            _stateCenterLabel = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter,
                AutoSize = false,
                BackColor = Color.Transparent,
                Size = new Size(80, 40)
            };
            stateBox.Controls.Add(_stateChart);
            stateBox.Controls.Add(_stateCenterLabel);
            Controls.Add(stateBox);

            // ===== Блок "Сводка" =====
            var summaryBox = CreateCard("Сводка", 744, 50, 320, 240);
            _summaryLabel = new Label
            {
                Text = "Загрузка...",
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(16, 36),
                Size = new Size(290, 190),
                AutoSize = false
            };
            summaryBox.Controls.Add(_summaryLabel);
            Controls.Add(summaryBox);

            // ===== Блок "Динамика продаж за последние 10 дней" =====
            var salesBox = CreateCard("Динамика продаж за последние 10 дней", 0, 304, 744, 320);

            _bySumButton = new Button
            {
                Text = "По сумме",
                Location = new Point(16, 36),
                Size = new Size(110, 28),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(13, 110, 253),
                ForeColor = Color.White
            };
            _bySumButton.FlatAppearance.BorderSize = 0;

            _byCountButton = new Button
            {
                Text = "По количеству",
                Location = new Point(134, 36),
                Size = new Size(110, 28),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(233, 236, 239),
                ForeColor = Color.Black
            };
            _byCountButton.FlatAppearance.BorderSize = 0;

            _bySumButton.Click += (_, _) => { UpdateSalesChart(true); SetSalesToggle(true); };
            _byCountButton.Click += (_, _) => { UpdateSalesChart(false); SetSalesToggle(false); };

            _salesChart = new Chart { Location = new Point(16, 76), Size = new Size(712, 220) };
            var salesArea = new ChartArea("main");
            salesArea.AxisX.MajorGrid.LineColor = Color.Gainsboro;
            salesArea.AxisY.MajorGrid.LineColor = Color.Gainsboro;
            _salesChart.ChartAreas.Add(salesArea);

            salesBox.Controls.Add(_bySumButton);
            salesBox.Controls.Add(_byCountButton);
            salesBox.Controls.Add(_salesChart);
            Controls.Add(salesBox);

            // ===== Блок "Новости" =====
            var newsBox = CreateCard("Новости", 760, 304, 304, 320);
            var newsList = new ListBox
            {
                Location = new Point(12, 36),
                Size = new Size(280, 270),
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 9F)
            };
            newsList.Items.AddRange(new object[]
            {
                "29.01.26 — Терминалы получили новый прайс от поставщика",
                "31.12.25 — С Новым годом! Поздравление от ООО Торговые Автоматы",
                "28.12.25 — Ставки НДС 5% и 7% для УСН",
                "04.12.25 — Релиз новой версии CRM-системы",
                "27.11.25 — Новые модели снековых автоматов",
                "20.11.25 — Получение сертификата PCI DSS 4.0.1"
            });
            newsBox.Controls.Add(newsList);
            Controls.Add(newsBox);
        }

        private static Chart CreateDoughnutChart()
        {
            var chart = new Chart();
            var area = new ChartArea("main")
            {
                BackColor = Color.Transparent
            };
            chart.ChartAreas.Add(area);
            var legend = new Legend("legend") { Docking = Docking.Bottom };
            chart.Legends.Add(legend);
            return chart;
        }

        private static Panel CreateCard(string title, int x, int y, int width, int height)
        {
            var panel = new Panel
            {
                Location = new Point(x, y),
                Size = new Size(width, height),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            var titleLabel = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Location = new Point(12, 8),
                AutoSize = true
            };
            panel.Controls.Add(titleLabel);
            return panel;
        }

        public async Task RefreshDataAsync()
        {
            try
            {
                var efficiency = await ApiClient.GetEfficiencyAsync();
                _efficiencyChart.Series.Clear();
                var effSeries = new Series("Эффективность") { ChartType = SeriesChartType.Doughnut };
                effSeries.Points.AddXY("Работает", efficiency.WorkingMachines);
                effSeries.Points.AddXY("Не работает", efficiency.TotalMachines - efficiency.WorkingMachines);
                effSeries.Points[0].Color = Color.FromArgb(40, 167, 69);
                effSeries.Points[1].Color = Color.FromArgb(222, 226, 230);
                effSeries.Points[0].LegendText = "Работает";
                effSeries.Points[1].LegendText = "Не работает";
                _efficiencyChart.Series.Add(effSeries);
                _efficiencyLabel.Text = $"Работающих автоматов - {efficiency.EfficiencyPercent:0.#}%";

                var states = await ApiClient.GetNetworkStateAsync();
                _stateChart.Series.Clear();
                var stateSeries = new Series("Состояние") { ChartType = SeriesChartType.Doughnut };
                foreach (var state in states)
                {
                    int idx = stateSeries.Points.AddXY(state.StatusName, state.Count);
                    stateSeries.Points[idx].Color = state.StatusName switch
                    {
                        "Работает" => Color.FromArgb(40, 167, 69),
                        "Вышел из строя" => Color.FromArgb(220, 53, 69),
                        _ => Color.FromArgb(13, 110, 253)
                    };
                    stateSeries.Points[idx].LegendText = $"{state.StatusName}: {state.Count}";
                }
                _stateChart.Series.Add(stateSeries);

                var summary = await ApiClient.GetSummaryAsync();
                _summaryLabel.Text =
                    $"Денег в ТА:               {summary.MoneyInMachines:N0} р.\n" +
                    $"Сдача в ТА:               {summary.ChangeInMachines:N0} р.\n\n" +
                    $"Выручка, сегодня:    {summary.RevenueToday:N0} р.\n" +
                    $"Выручка, вчера:        {summary.RevenueYesterday:N0} р.\n\n" +
                    $"Обслужено ТА:\n" +
                    $"  сегодня / вчера:     {summary.ServicedToday} / {summary.ServicedYesterday}\n\n" +
                    $"Всего ТА в сети:        {summary.TotalMachines}";

                _salesData = await ApiClient.GetSalesDynamicsAsync(10);
                UpdateSalesChart(true);
                SetSalesToggle(true);
            }
            catch (Exception ex)
            {
                _summaryLabel.Text = $"Ошибка загрузки данных: {ex.Message}";
            }
        }

        private void SetSalesToggle(bool bySum)
        {
            _bySumButton.BackColor = bySum ? Color.FromArgb(13, 110, 253) : Color.FromArgb(233, 236, 239);
            _bySumButton.ForeColor = bySum ? Color.White : Color.Black;
            _byCountButton.BackColor = !bySum ? Color.FromArgb(13, 110, 253) : Color.FromArgb(233, 236, 239);
            _byCountButton.ForeColor = !bySum ? Color.White : Color.Black;
        }

        private void UpdateSalesChart(bool bySum)
        {
            _salesChart.Series.Clear();
            var series = new Series(bySum ? "Сумма продаж, р." : "Количество продаж, шт.")
            {
                ChartType = SeriesChartType.Column,
                Color = Color.FromArgb(108, 178, 255)
            };

            foreach (var point in _salesData)
            {
                var label = point.Date.ToString("dd.MM");
                if (bySum)
                    series.Points.AddXY(label, point.TotalAmount);
                else
                    series.Points.AddXY(label, point.TotalQuantity);
            }

            _salesChart.Series.Add(series);
            _salesChart.ChartAreas[0].AxisX.Interval = 1;
        }
    }
}
