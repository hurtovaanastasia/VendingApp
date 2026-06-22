namespace FranchisorDesktop.Models
{
    public class VendingMachine
    {
        public int MachineId { get; set; }
        public int? CompanyId { get; set; }
        public string? CompanyName { get; set; }
        public int? ModemId { get; set; }
        public string? ModemNumber { get; set; }
        public string Location { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public int PaymentTypeID { get; set; }
        public string PaymentName { get; set; } = string.Empty;
        public decimal FullIncome { get; set; }
        public string SerialNumber { get; set; } = string.Empty;
        public string InventoryNumber { get; set; } = string.Empty;
        public string? Manufacturer { get; set; }
        public DateTime ManufactureDate { get; set; }
        public DateTime DateOfCommissioning { get; set; }
        public DateTime LastVerificationDate { get; set; }
        public int? VerificationInterval { get; set; }
        public DateTime? NextVerificationDate { get; set; }
        public int ResourceHours { get; set; }
        public DateTime DateOfNextFixing { get; set; }
        public int MaintenanceTimeHours { get; set; }
        public int MachineStatusID { get; set; }
        public string StatusName { get; set; } = string.Empty;
        public int CountryID { get; set; }
        public string CountryName { get; set; } = string.Empty;
        public DateTime InventoryDate { get; set; }
        public int? LastCheckedByUserID { get; set; }
        public string? LastCheckedByUserName { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class VendingMachineCreateDto
    {
        public int? CompanyId { get; set; }
        public int? ModemId { get; set; }
        public string Location { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public int PaymentTypeID { get; set; }
        public decimal FullIncome { get; set; } = 0;
        public string SerialNumber { get; set; } = string.Empty;
        public string InventoryNumber { get; set; } = string.Empty;
        public string? Manufacturer { get; set; }
        public DateTime ManufactureDate { get; set; }
        public DateTime DateOfCommissioning { get; set; }
        public DateTime LastVerificationDate { get; set; }
        public int? VerificationInterval { get; set; }
        public int ResourceHours { get; set; }
        public DateTime DateOfNextFixing { get; set; }
        public int MaintenanceTimeHours { get; set; }
        public int MachineStatusID { get; set; }
        public int CountryID { get; set; }
        public DateTime InventoryDate { get; set; }
        public int? LastCheckedByUserID { get; set; }
    }
}

