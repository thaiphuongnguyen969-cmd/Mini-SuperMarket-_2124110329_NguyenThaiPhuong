using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace MiniSupermarket.WinForms
{
    public static class SessionManager
    {
        public static string JwtToken { get; private set; } = string.Empty;
        public static string CurrentRole { get; private set; } = string.Empty;

        internal static void Start(string jwtToken, string role)
        {
            JwtToken = jwtToken;
            CurrentRole = role;
        }

        internal static void Clear()
        {
            JwtToken = string.Empty;
            CurrentRole = string.Empty;
        }
    }

    public static class ApiClientService
    {
        private static readonly HttpClient _client = new()
        {
            BaseAddress = new Uri("https://localhost:7123/api/")
        };

        public static async Task<bool> LoginAsync(string username, string password)
        {
            using var response = await _client.PostAsJsonAsync("auth/login", new
            {
                Username = username,
                Password = password
            });

            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                return false;
            }

            if (!response.IsSuccessStatusCode)
            {
                string body = await response.Content.ReadAsStringAsync();
                throw new HttpRequestException(
                    $"Đăng nhập thất bại: {(int)response.StatusCode} {response.ReasonPhrase}. {body}");
            }

            var login = await response.Content.ReadFromJsonAsync<LoginResponse>();
            if (login is null || string.IsNullOrWhiteSpace(login.Token) ||
                (login.Role != "Admin" && login.Role != "Cashier"))
            {
                throw new InvalidDataException("Server trả về thông tin đăng nhập không hợp lệ.");
            }

            SessionManager.Start(login.Token, login.Role);
            _client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
            return true;
        }

        public static HttpClient GetAuthenticatedClient()
        {
            if (string.IsNullOrWhiteSpace(SessionManager.JwtToken))
            {
                throw new InvalidOperationException("Vui lòng đăng nhập trước khi gọi API.");
            }

            _client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
            return _client;
        }

        public static void Logout()
        {
            SessionManager.Clear();
            _client.DefaultRequestHeaders.Authorization = null;
        }

        private sealed class LoginResponse
        {
            public string Token { get; set; } = string.Empty;
            public string Role { get; set; } = string.Empty;
        }
    }
}
