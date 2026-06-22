namespace FranchisorDesktop.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public int RoleId { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public string? Login { get; set; }
        public string? PhotoPath { get; set; }

        // "Иванов А.А." - фамилия и инициалы
        public string ShortName
        {
            get
            {
                var parts = FullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length == 0)
                    return FullName;

                var result = parts[0];
                for (int i = 1; i < parts.Length; i++)
                    result += $" {parts[i][0]}.";

                return result;
            }
        }
    }
}
