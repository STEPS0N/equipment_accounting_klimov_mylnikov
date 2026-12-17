using models_library.Models;
using models_library.Models.ModelsDTO;
using Newtonsoft.Json;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;

namespace wpf_equipment_accounting.Classes.Context
{
    public class RoomItem
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    public class ResponsiblePersonItem
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
    }

    public static class LocalTestDataStore
    {
        public static bool UseLocalTestData { get; set; } = false;

        private static int _nextEquipmentId = 4;

        public static List<RoomItem> Rooms { get; } = new List<RoomItem>
        {
            new RoomItem { Id = 1, Name = "Ауд. 101 — Компьютерный класс" },
            new RoomItem { Id = 2, Name = "Ауд. 204 — Лаборатория" },
            new RoomItem { Id = 3, Name = "Ауд. 305 — Переговорная" },
            new RoomItem { Id = 4, Name = "Склад №1" }
        };

        public static List<ResponsiblePersonItem> ResponsiblePersons { get; } = new List<ResponsiblePersonItem>
        {
            new ResponsiblePersonItem { Id = 1, FullName = "Иванов Иван Иванович" },
            new ResponsiblePersonItem { Id = 2, FullName = "Петрова Анна Сергеевна" },
            new ResponsiblePersonItem { Id = 3, FullName = "Сидоров Алексей Петрович" }
        };

        public static List<EquipmentReadDto> Equipments { get; } = new List<EquipmentReadDto>
        {
            new EquipmentReadDto
            {
                Id = 1,
                Name = "Ноутбук Lenovo ThinkPad E15",
                InventoryNumber = "INV-101",
                EquipmentTypeName = "Компьютер / Моноблок",
                Characteristics = "Ryzen 5, 16 ГБ ОЗУ, SSD 512 ГБ",
                CurrentRoomId = 1,
                CurrentMolId = 1,
                CommissionedAt = DateOnly.FromDateTime(DateTime.Today.AddMonths(-6)),
                Status = "InUse",
                Comment = "Тестовая позиция №1"
            },
            new EquipmentReadDto
            {
                Id = 2,
                Name = "Монитор Dell P2422H",
                InventoryNumber = "INV-102",
                EquipmentTypeName = "Монитор / Проектор",
                Characteristics = "24 дюйма, Full HD, IPS",
                CurrentRoomId = 2,
                CurrentMolId = 2,
                CommissionedAt = DateOnly.FromDateTime(DateTime.Today.AddMonths(-3)),
                Status = "InUse",
                Comment = "Тестовая позиция №2"
            },
            new EquipmentReadDto
            {
                Id = 3,
                Name = "Принтер HP LaserJet Pro M404dn",
                InventoryNumber = "INV-103",
                EquipmentTypeName = "МФУ / Принтер",
                Characteristics = "Лазерный, двусторонняя печать, сеть",
                CurrentRoomId = 4,
                CurrentMolId = 3,
                CommissionedAt = DateOnly.FromDateTime(DateTime.Today.AddMonths(-1)),
                Status = "Reserve",
                Comment = "Находится на складе"
            }
        };

        public static int NextEquipmentId() => _nextEquipmentId++;
    }

    public class EquipmentContext
    {
        private static string url = ApiConfig.BaseUrl;

        public static async Task<List<EquipmentReadDto>?> Get()
        {
            if (LocalTestDataStore.UseLocalTestData)
            {
                return await Task.FromResult(
                    LocalTestDataStore.Equipments.Select(CloneEquipment).ToList());
            }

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
            if (LocalTestDataStore.UseLocalTestData)
            {
                var item = LocalTestDataStore.Equipments.FirstOrDefault(x => x.Id == id);
                return await Task.FromResult(item != null ? CloneEquipment(item) : null);
            }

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
            if (LocalTestDataStore.UseLocalTestData)
            {
                var types = await EquipmentTypeContext.Get();
                var typeName = types?.FirstOrDefault(t => t.Id == dto.EquipmentTypeId)?.Name;

                var created = new EquipmentReadDto
                {
                    Id = LocalTestDataStore.NextEquipmentId(),
                    UserId = dto.UserId,
                    Name = dto.Name,
                    InventoryNumber = dto.InventoryNumber,
                    EquipmentTypeName = typeName,
                    Characteristics = dto.Characteristics,
                    CurrentRoomId = dto.CurrentRoomId,
                    CurrentMolId = dto.CurrentMolId,
                    CommissionedAt = dto.CommissionedAt,
                    Status = EquipmentStatus.InUse.ToString(),
                    ImageUrl = dto.ImageUrl,
                    Comment = dto.Comment
                };

                LocalTestDataStore.Equipments.Add(created);
                return await Task.FromResult(true);
            }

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
            if (LocalTestDataStore.UseLocalTestData)
            {
                var existing = LocalTestDataStore.Equipments.FirstOrDefault(x => x.Id == id);
                if (existing == null)
                    throw new Exception("Оборудование не найдено");

                var types = await EquipmentTypeContext.Get();
                var typeName = types?.FirstOrDefault(t => t.Id == dto.EquipmentTypeId)?.Name;

                existing.UserId = dto.UserId;
                existing.Name = dto.Name;
                existing.EquipmentTypeName = typeName ?? existing.EquipmentTypeName;
                existing.Characteristics = dto.Characteristics;
                existing.CurrentRoomId = dto.CurrentRoomId;
                existing.CurrentMolId = dto.CurrentMolId;
                existing.CommissionedAt = dto.CommissionedAt;
                existing.ImageUrl = dto.ImageUrl;
                existing.Comment = dto.Comment;

                return await Task.FromResult(true);
            }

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
            if (LocalTestDataStore.UseLocalTestData)
            {
                var existing = LocalTestDataStore.Equipments.FirstOrDefault(x => x.Id == id);
                if (existing == null)
                    throw new Exception("Оборудование не найдено");

                LocalTestDataStore.Equipments.Remove(existing);
                return await Task.FromResult(true);
            }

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

        private static EquipmentReadDto CloneEquipment(EquipmentReadDto item)
        {
            return new EquipmentReadDto
            {
                Id = item.Id,
                UserId = item.UserId,
                Name = item.Name,
                InventoryNumber = item.InventoryNumber,
                EquipmentTypeName = item.EquipmentTypeName,
                Characteristics = item.Characteristics,
                CurrentRoomId = item.CurrentRoomId,
                CurrentMolId = item.CurrentMolId,
                CommissionedAt = item.CommissionedAt,
                Status = item.Status,
                ImageUrl = item.ImageUrl,
                Comment = item.Comment
            };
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
