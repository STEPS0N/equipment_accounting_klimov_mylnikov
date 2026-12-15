using System.Net.Http;
using models_library.Models;
using Newtonsoft.Json;

namespace wpf_equipment_accounting.Classes.Context
{
    public class AuditLogContext
    {
        private static string url => ApiConfig.BaseUrl;

        public static async Task<List<AuditLog>?> Get()
        {
            using (HttpClient client = new HttpClient())
            {
                var response = await client.GetAsync(url + "AuditLog");
                var responseBody = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                    return JsonConvert.DeserializeObject<List<AuditLog>>(responseBody);

                throw new Exception($"Ошибка получения журнала аудита: {(int)response.StatusCode} — {responseBody}");
            }
        }
    }
}
