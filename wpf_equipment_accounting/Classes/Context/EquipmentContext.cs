using models_library.Models;
using models_library.Models.ModelsDTO;
using Newtonsoft.Json;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;

namespace wpf_equipment_accounting.Classes.Context
{
    public class EquipmentContext
    {
        private static string url = ApiConfig.BaseUrl;

        public static async Task<List<EquipmentReadDto>?> Get()
        {
            using (HttpClient client = new HttpClient())
            {
                var response = await client.GetAsync(url + "Equipment");
                var responseBody = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    return JsonConvert.DeserializeObject<List<EquipmentReadDto>>(responseBody);
                }

                return new List<EquipmentReadDto>();
            }
        }

        public static async Task<EquipmentReadDto?> GetById(int id)
        {
            using (HttpClient client = new HttpClient())
            {
                var response = await client.GetAsync(url + $"Equipment/{id}");
                var responseBody = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                    return JsonConvert.DeserializeObject<EquipmentReadDto>(responseBody);

                if (response.StatusCode == HttpStatusCode.NotFound)
                    return null;

                throw new Exception($"Ошибка получения оборудования: {(int)response.StatusCode} — {responseBody}");
            }
        }

        public static async Task<bool> Add(EquipmentCreateDto dto)
        {
            using (HttpClient client = new HttpClient())
            {
                var json = JsonConvert.SerializeObject(dto);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync(url + "Equipment/Add", content);
                var responseBody = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                    return true;

                if (response.StatusCode == HttpStatusCode.BadRequest)
                    throw new Exception(string.IsNullOrWhiteSpace(responseBody) ? "Некорректные данные" : responseBody);

                throw new Exception($"Ошибка добавления оборудования: {(int)response.StatusCode} — {responseBody}");
            }
        }

        public static async Task<bool> Update(int id, EquipmentUpdateDto dto)
        {
            using (HttpClient client = new HttpClient())
            {
                var json = JsonConvert.SerializeObject(dto);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PutAsync(url + $"Equipment/Update/{id}", content);
                var responseBody = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                    return true;

                if (response.StatusCode == HttpStatusCode.NotFound)
                    throw new Exception("Оборудование не найдено");

                if (response.StatusCode == HttpStatusCode.BadRequest)
                    throw new Exception(string.IsNullOrWhiteSpace(responseBody) ? "Некорректные данные" : responseBody);

                throw new Exception($"Ошибка обновления оборудования: {(int)response.StatusCode} — {responseBody}");
            }
        }

        // Добавил id пользователя в запрос для просмотра кто удалил в логировании
        public static async Task<bool> Delete(int id, int? userId)
        {
            using (HttpClient client = new HttpClient())
            {
                var response = await client.DeleteAsync(url + $"Equipment/Delete/{id}?userId={userId}");
                var responseBody = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                    return true;

                if (response.StatusCode == HttpStatusCode.NotFound)
                    throw new Exception("Оборудование не найдено");

                throw new Exception($"Ошибка удаления оборудования: {(int)response.StatusCode} — {responseBody}");
            }
        }

        public static async Task<string> GenerateAiImage(string name, string? equipmentTypeName, string? characteristics)
        {
            using (HttpClient client = new HttpClient { Timeout = TimeSpan.FromSeconds(90) })
            {
                var dto = new GenerateImageRequestDto
                {
                    Name = name,
                    EquipmentTypeName = equipmentTypeName,
                    Characteristics = characteristics
                };

                var json = JsonConvert.SerializeObject(dto);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync(url + "Equipment/GenerateImage", content);
                var responseBody = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var result = JsonConvert.DeserializeObject<GenerateImageResponseDto>(responseBody);
                    if (result != null && !string.IsNullOrWhiteSpace(result.ImageUrl))
                        return result.ImageUrl;

                    throw new Exception("Сервер не вернул ссылку на изображение.");
                }

                throw new Exception($"Ошибка генерации фото: {(int)response.StatusCode} — {responseBody}");
            }
        }

        public static async Task<string> UploadImage(string localFilePath)
        {
            using (HttpClient client = new HttpClient { Timeout = TimeSpan.FromSeconds(60) })
            using (var form = new MultipartFormDataContent())
            using (var fileStream = File.OpenRead(localFilePath))
            {
                var fileContent = new StreamContent(fileStream);
                form.Add(fileContent, "file", Path.GetFileName(localFilePath));

                var response = await client.PostAsync(url + "Equipment/UploadImage", form);
                var responseBody = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var result = JsonConvert.DeserializeObject<GenerateImageResponseDto>(responseBody);
                    if (result != null && !string.IsNullOrWhiteSpace(result.ImageUrl))
                        return result.ImageUrl;

                    throw new Exception("Сервер не вернул ссылку на загруженное изображение.");
                }

                throw new Exception($"Ошибка загрузки фото: {(int)response.StatusCode} — {responseBody}");
            }
        }
    }
}
