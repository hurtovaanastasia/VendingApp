namespace FranchisorDesktop.Models
{
    public class NetworkStateItem
    {
        public string StatusName { get; set; } = string.Empty;
        public int Count { get; set; }
    }

    public class NetworkEfficiency
    {
        public int TotalMachines { get; set; }
        public int WorkingMachines { get; set; }
        public double EfficiencyPercent { get; set; }
    }

    public class SalesDynamicsPoint
    {
        public DateTime Date { get; set; }
        public decimal TotalAmount { get; set; }
        public int TotalQuantity { get; set; }
    }

    public class DashboardSummary
    {
        public decimal MoneyInMachines { get; set; }
        public decimal ChangeInMachines { get; set; }
        public decimal RevenueToday { get; set; }
        public decimal RevenueYesterday { get; set; }
        public int ServicedToday { get; set; }
        public int ServicedYesterday { get; set; }
        public int TotalMachines { get; set; }
    }
}
