using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using models_library.Models.ModelsDTO;
using Newtonsoft.Json;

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

        public static async Task<bool> Update(int id, EquipmentCreateDto dto)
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

        public static async Task<bool> Delete(int id)
        {
            using (HttpClient client = new HttpClient())
            {
                var response = await client.DeleteAsync(url + $"Equipment/Delete/{id}");
                var responseBody = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                    return true;

                if (response.StatusCode == HttpStatusCode.NotFound)
                    throw new Exception("Оборудование не найдено");

                throw new Exception($"Ошибка удаления оборудования: {(int)response.StatusCode} — {responseBody}");
            }
        }
    }
}
