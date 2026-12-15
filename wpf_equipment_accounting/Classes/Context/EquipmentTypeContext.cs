using models_library.Models.ModelsDTO;
using Newtonsoft.Json;
using System.Net.Http;
using System.Net;
using System.Text;

namespace wpf_equipment_accounting.Classes.Context
{
    public class EquipmentTypeContext
    {
        private static string url = ApiConfig.BaseUrl;

        public static async Task<List<EquipmentTypeReadDto>?> Get()
        {
            using (HttpClient client = new HttpClient())
            {
                var response = await client.GetAsync(url + "EquipmentTypes");
                var responseBody = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    return JsonConvert.DeserializeObject<List<EquipmentTypeReadDto>>(responseBody);
                }

                return new List<EquipmentTypeReadDto>();
            }
        }

        public static async Task<bool> Add(string name)
        {
            using (HttpClient client = new HttpClient())
            {
                var json = JsonConvert.SerializeObject(new { name });
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync(url + "EquipmentTypes", content);
                var responseBody = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                    return true;

                if (response.StatusCode == HttpStatusCode.BadRequest)
                    throw new Exception("Такой тип уже существует");

                throw new Exception($"Ошибка добавления: {(int)response.StatusCode} — {responseBody}");
            }
        }

        public static async Task<bool> Update(int id, string name)
        {
            using (HttpClient client = new HttpClient())
            {
                var json = JsonConvert.SerializeObject(new { name });
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync(url + $"EquipmentTypes/{id}", content);
                var responseBody = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                    return true;

                if (response.StatusCode == HttpStatusCode.NotFound)
                    throw new Exception("Тип не найден");

                if (response.StatusCode == HttpStatusCode.BadRequest)
                    throw new Exception(string.IsNullOrWhiteSpace(responseBody) ? "Некорректные данные" : responseBody);

                throw new Exception($"Ошибка обновления: {(int)response.StatusCode} — {responseBody}");
            }
        }

        public static async Task<bool> Delete(int id)
        {
            using (HttpClient client = new HttpClient())
            {
                var response = await client.DeleteAsync(url + $"EquipmentTypes/{id}");
                var responseBody = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                    return true;

                if (response.StatusCode == HttpStatusCode.NotFound)
                    throw new Exception("Тип не найден");

                if (response.StatusCode == HttpStatusCode.BadRequest)
                    throw new Exception(string.IsNullOrWhiteSpace(responseBody) ? "Нельзя удалить тип" : responseBody);

                throw new Exception($"Ошибка удаления: {(int)response.StatusCode} — {responseBody}");
            }
        }
    }
}
