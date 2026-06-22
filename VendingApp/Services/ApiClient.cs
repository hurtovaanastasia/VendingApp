using System.Net.Http.Json;
using System.Text.Json;
using FranchisorDesktop.Models;

namespace FranchisorDesktop.Services
{
    public static class ApiClient
    {
        private static readonly HttpClient Http = new()
        {
            BaseAddress = new Uri("http://localhost:8086/api/v1/")
        };

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public static async Task<User?> LoginAsync(string login, string password)
        {
            var response = await Http.PostAsJsonAsync("auth/login", new { login, password });
            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadFromJsonAsync<User>(JsonOptions);
        }

        public static async Task<List<VendingMachine>> GetMachinesAsync()
        {
            var result = await Http.GetFromJsonAsync<List<VendingMachine>>("vendingmachines", JsonOptions);
            return result ?? new List<VendingMachine>();
        }

        public static async Task<VendingMachine?> GetMachineAsync(int id)
        {
            return await Http.GetFromJsonAsync<VendingMachine>($"vendingmachines/{id}", JsonOptions);
        }

        public static async Task<(bool Success, string? Error)> CreateMachineAsync(VendingMachineCreateDto dto)
        {
            var response = await Http.PostAsJsonAsync("vendingmachines", dto);
            if (response.IsSuccessStatusCode)
                return (true, null);

            return (false, await ReadErrorAsync(response));
        }

        public static async Task<(bool Success, string? Error)> UpdateMachineAsync(int id, VendingMachineCreateDto dto)
        {
            var response = await Http.PutAsJsonAsync($"vendingmachines/{id}", dto);
            if (response.IsSuccessStatusCode)
                return (true, null);

            return (false, await ReadErrorAsync(response));
        }

        public static async Task<bool> DeleteMachineAsync(int id)
        {
            var response = await Http.DeleteAsync($"vendingmachines/{id}");
            return response.IsSuccessStatusCode;
        }

        public static async Task<bool> UnbindModemAsync(int id)
        {
            var response = await Http.PutAsync($"vendingmachines/{id}/unbind-modem", null);
            return response.IsSuccessStatusCode;
        }

        public static async Task<List<Lookup>> GetLookupAsync(string name)
        {
            var result = await Http.GetFromJsonAsync<List<Lookup>>($"lookups/{name}", JsonOptions);
            return result ?? new List<Lookup>();
        }

        public static async Task<NetworkEfficiency> GetEfficiencyAsync()
        {
            return await Http.GetFromJsonAsync<NetworkEfficiency>("dashboard/efficiency", JsonOptions)
                   ?? new NetworkEfficiency();
        }

        public static async Task<List<NetworkStateItem>> GetNetworkStateAsync()
        {
            var result = await Http.GetFromJsonAsync<List<NetworkStateItem>>("dashboard/network-state", JsonOptions);
            return result ?? new List<NetworkStateItem>();
        }

        public static async Task<List<SalesDynamicsPoint>> GetSalesDynamicsAsync(int days = 10)
        {
            var result = await Http.GetFromJsonAsync<List<SalesDynamicsPoint>>($"dashboard/sales-dynamics?days={days}", JsonOptions);
            return result ?? new List<SalesDynamicsPoint>();
        }

        public static async Task<DashboardSummary> GetSummaryAsync()
        {
            return await Http.GetFromJsonAsync<DashboardSummary>("dashboard/summary", JsonOptions)
                   ?? new DashboardSummary();
        }

        public static async Task SendNotificationLogAsync(NotificationItem item)
        {
            await Http.PostAsJsonAsync("notifications/log", new
            {
                severity = item.Severity.ToString(),
                message = item.Message,
                timestamp = item.Timestamp
            });
        }

        private static async Task<string?> ReadErrorAsync(HttpResponseMessage response)
        {
            try
            {
                var json = await response.Content.ReadFromJsonAsync<JsonElement>();
                if (json.TryGetProperty("message", out var message))
                    return message.GetString();
            }
            catch
            {
                // ignore
            }

            return $"Ошибка сервера ({(int)response.StatusCode})";
        }
    }
}
