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
                var response = await client.GetAsync(url + "EquipmentType");
                var responseBody = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    return JsonConvert.DeserializeObject<List<EquipmentTypeReadDto>>(responseBody);
                }

                return new List<EquipmentTypeReadDto>();
            }
        }

        public static async Task<bool> Add(EquipmentTypeCreateDto dto)
        {
            using (HttpClient client = new HttpClient())
            {
                var json = JsonConvert.SerializeObject(dto);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync(url + "EquipmentType/Add", content);
                var responseBody = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                    return true;

                if (response.StatusCode == HttpStatusCode.BadRequest)
                    throw new Exception("Такой тип уже существует");

                throw new Exception($"Ошибка добавления: {(int)response.StatusCode} — {responseBody}");
            }
        }

        public static async Task<bool> Update(int id, EquipmentTypeCreateDto dto)
        {
            using (HttpClient client = new HttpClient())
            {
                var json = JsonConvert.SerializeObject(dto);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PutAsync(url + $"EquipmentType/Update/{id}", content);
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

        public static async Task<bool> Delete(int id, int? userId)
        {
            using (HttpClient client = new HttpClient())
            {
                var response = await client.DeleteAsync(url + $"EquipmentType/Delete/{id}?userId={userId}");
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
