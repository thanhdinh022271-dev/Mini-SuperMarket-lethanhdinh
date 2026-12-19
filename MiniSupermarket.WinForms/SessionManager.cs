using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;

namespace MiniSupermarket.WinForms
{
    // Quản lý phiên đăng nhập dùng chung cho toàn ứng dụng
    public static class SessionManager
    {
        // JWT Token nhận được từ API sau khi đăng nhập
        public static string JwtToken { get; set; } = string.Empty;

        // Vai trò người dùng: Admin, Cashier hoặc Warehouse
        public static string CurrentRole { get; set; } = string.Empty;

        // Tên tài khoản đang đăng nhập
        public static string CurrentUsername { get; set; } = string.Empty;

        // Họ tên nhân viên đang đăng nhập
        public static string CurrentFullName { get; set; } = string.Empty;

        // Kiểm tra trạng thái đăng nhập
        public static bool IsLoggedIn =>
            !string.IsNullOrWhiteSpace(JwtToken);

        // Xóa phiên đăng nhập khi đăng xuất
        public static void ClearSession()
        {
            JwtToken = string.Empty;
            CurrentRole = string.Empty;
            CurrentUsername = string.Empty;
            CurrentFullName = string.Empty;
            ApiClientService.ClearBearerToken();
        }
    }

    // Lớp dịch vụ hỗ trợ gọi API có gắn kèm Bearer Token dùng chung cho các Form con
    public static class ApiClientService
    {
        private static readonly HttpClient _client = new HttpClient
        {
            BaseAddress = new Uri("https://localhost:7256/api/")
        };

        public static HttpClient Client
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(SessionManager.JwtToken))
                {
                    _client.DefaultRequestHeaders.Authorization =
                        new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
                }
                else
                {
                    _client.DefaultRequestHeaders.Authorization = null;
                }

                return _client;
            }
        }

        public static void SetBearerToken(string token)
        {
            _client.DefaultRequestHeaders.Authorization = string.IsNullOrWhiteSpace(token)
                ? null
                : new AuthenticationHeaderValue("Bearer", token);
        }

        public static void ClearBearerToken()
        {
            _client.DefaultRequestHeaders.Authorization = null;
        }

        // Hàm gọi API đăng nhập lấy Token
        public static async Task<bool> LoginAsync(string username, string password)
        {
            var loginObj = new { Username = username, Password = password };
            var response = await _client.PostAsJsonAsync("auth/login", loginObj);

            if (response.IsSuccessStatusCode)
            {
                var jsonString = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(jsonString);
                SessionManager.JwtToken = doc.RootElement.GetProperty("token").GetString() ?? string.Empty;
                SessionManager.CurrentRole = doc.RootElement.GetProperty("role").GetString() ?? string.Empty;
                SessionManager.CurrentUsername = username;
                if (doc.RootElement.TryGetProperty("fullName", out var fullNameEl))
                {
                    SessionManager.CurrentFullName = fullNameEl.GetString() ?? string.Empty;
                }

                SetBearerToken(SessionManager.JwtToken);
                return true;
            }

            return false;
        }

        // Hàm gọi API lấy dữ liệu có gắn kèm Bearer Token bảo mật
        public static async Task<string> GetDataWithTokenAsync(string endpoint)
        {
            var response = await Client.GetAsync(endpoint);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadAsStringAsync();
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                throw new Exception("Phiên làm việc hết hạn hoặc chưa đăng nhập!");
            }

            throw new Exception("Lỗi khi gọi dữ liệu từ Server.");
        }
    }
}
