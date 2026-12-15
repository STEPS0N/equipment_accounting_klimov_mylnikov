using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using models_library.Models;

namespace wpf_equipment_accounting.Classes.Context
{
    public class AuthContext
    {
        private static string url => ApiConfig.BaseUrl;

        public static async Task<AuthResult?> Login(string login, string password)
        {
            using var client = new HttpClient();
            using var response = await client.PostAsJsonAsync(url + "Authorisation/Login", new { login, password });

            if (!response.IsSuccessStatusCode)
            {
                var body = await response.Content.ReadAsStringAsync();
                throw new Exception($"Ошибка авторизации: {(int)response.StatusCode} — {body}");
            }

            using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            var root = doc.RootElement;

            return new AuthResult
            {
                UserId = root.GetProperty("userId").GetInt32(),
                FullName = root.TryGetProperty("fullName", out var fn) ? fn.GetString() : null,
                Role = root.TryGetProperty("role", out var r) ? r.GetString() : "MOL"
            };
        }
    }
}
