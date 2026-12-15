using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using models_library.Models.ModelsDTO;
using Newtonsoft.Json;

namespace wpf_equipment_accounting.Classes.Context
{
    public class MovementContext
    {
        private static string url => ApiConfig.BaseUrl;

        public static async Task<List<MovementReadDto>?> GetHistory(int equipmentId)
        {
            using (HttpClient client = new HttpClient())
            {
                var response = await client.GetAsync(url + $"EquipmentMovements/{equipmentId}/history");
                var responseBody = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                    return JsonConvert.DeserializeObject<List<MovementReadDto>>(responseBody);

                if (response.StatusCode == HttpStatusCode.NoContent)
                    return new List<MovementReadDto>();

                throw new Exception($"Ошибка получения истории: {(int)response.StatusCode} — {responseBody}");
            }
        }

        public static async Task<bool> Add(MovementCreateDto dto)
        {
            using (HttpClient client = new HttpClient())
            {
                var json = JsonConvert.SerializeObject(dto);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync(url + "EquipmentMovements", content);
                var responseBody = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                    return true;

                if (response.StatusCode == HttpStatusCode.BadRequest)
                    throw new Exception(string.IsNullOrWhiteSpace(responseBody) ? "Некорректные данные" : responseBody);

                throw new Exception($"Ошибка перемещения: {(int)response.StatusCode} — {responseBody}");
            }
        }
    }
}
