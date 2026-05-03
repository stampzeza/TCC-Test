using AuthSystem.Frontend.Models;
using System.Text;
using System.Text.Json;

namespace AuthSystem.Frontend.Services
{
    public class ApiService
    {
        private readonly HttpClient _http;

        public ApiService(HttpClient http)
        {
            _http = http;
        }

        public async Task<string> Login(LoginModel model)
        {
            var json = JsonSerializer.Serialize(model);
            var res = await _http.PostAsync("https://localhost:7126/api/auth/login",
                new StringContent(json, Encoding.UTF8, "application/json"));

            var data = await res.Content.ReadAsStringAsync();
            return data;
        }

        public async Task<string> Register(RegisterModel model)
        {
            var json = JsonSerializer.Serialize(model);
            var res = await _http.PostAsync("https://localhost:7126/api/auth/register",
                new StringContent(json, Encoding.UTF8, "application/json"));

            return await res.Content.ReadAsStringAsync();
        }
    }
}
