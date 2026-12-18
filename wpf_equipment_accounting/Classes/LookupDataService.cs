using models_library.Models.ModelsDTO;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using wpf_equipment_accounting.Classes.Context;

namespace wpf_equipment_accounting.Classes
{
    public class RoomApiDto
    {
        public int Id { get; set; }
        public string Number { get; set; } = string.Empty;
    }

    public class EmployeeApiDto
    {
        private int _id;
        [JsonProperty("employeeId")] private int? EmployeeId { get; set; }
        [JsonProperty("employee_id")] private int? EmployeeIdSnake { get; set; }
        [JsonProperty("userId")] private int? UserId { get; set; }
        [JsonProperty("user_id")] private int? UserIdSnake { get; set; }

        public int Id
        {
            get => EmployeeId ?? EmployeeIdSnake ?? (_id > 0 ? _id : UserId ?? UserIdSnake ?? 0);
            set => _id = value;
        }
        public string FullName { get; set; } = string.Empty;
        [JsonProperty("full_name")] private string NameSnake { set => FullName = value; }
    }

    public static class LookupDataService
    {
        private static readonly HttpClient _httpClient = new HttpClient();

        private static List<RoomApiDto> _roomsCache = new List<RoomApiDto>();
        private static List<EmployeeApiDto> _employeesCache = new List<EmployeeApiDto>();

        public static IReadOnlyList<RoomApiDto> CachedRooms => _roomsCache;
        public static IReadOnlyList<EmployeeApiDto> CachedEmployees => _employeesCache;

        public static async Task EnsureLoadedAsync(bool forceRefresh = false)
        {
            if (LocalTestDataStore.UseLocalTestData)
            {
                _roomsCache = LocalTestDataStore.Rooms
                    .Select(r => new RoomApiDto { Id = r.Id, Number = r.Name })
                    .ToList();

                _employeesCache = LocalTestDataStore.ResponsiblePersons
                    .Select(p => new EmployeeApiDto { Id = p.Id, FullName = p.FullName })
                    .ToList();
                return;
            }

            if (!forceRefresh && _roomsCache.Count > 0 && _employeesCache.Count > 0)
                return;

            var roomsTask = GetRoomsFromApiAsync();
            var employeesTask = GetEmployeesFromApiAsync();

            await Task.WhenAll(roomsTask, employeesTask);

            if (roomsTask.Result != null)
                _roomsCache = roomsTask.Result;

            if (employeesTask.Result != null)
                _employeesCache = employeesTask.Result;
        }

        public static async Task<List<RoomApiDto>> GetRoomsFromApiAsync()
        {
            if (LocalTestDataStore.UseLocalTestData)
            {
                return LocalTestDataStore.Rooms
                    .Select(r => new RoomApiDto { Id = r.Id, Number = r.Name })
                    .ToList();
            }

            var url = ExternalAuthConfig.BuildRoomsUrl();
            var response = await _httpClient.GetAsync(url);
            var body = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception($"Ошибка получения аудиторий ({url}): {(int)response.StatusCode} — {body}");

            return JsonConvert.DeserializeObject<List<RoomApiDto>>(body) ?? new List<RoomApiDto>();
        }

        public static async Task<List<EmployeeApiDto>> GetEmployeesFromApiAsync()
        {
            if (LocalTestDataStore.UseLocalTestData)
            {
                return LocalTestDataStore.ResponsiblePersons
                    .Select(p => new EmployeeApiDto { Id = p.Id, FullName = p.FullName })
                    .ToList();
            }

            var url = ExternalAuthConfig.BuildUrl(ExternalAuthConfig.EmployeesEndpoint);
            var response = await _httpClient.GetAsync(url);
            var body = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception($"Ошибка получения сотрудников ({url}): {(int)response.StatusCode} — {body}");

            var employees = JsonConvert.DeserializeObject<List<EmployeeApiDto>>(body) ?? new List<EmployeeApiDto>();
            if (employees.Count > 0 && employees.All(e => e.Id <= 0))
                throw new Exception("Справочник сотрудников не вернул положительных ID. Проверьте поля ответа /api/Employees.");

            return employees.Where(e => e.Id > 0).ToList();
        }

        public static async Task<EmployeeApiDto?> GetEmployeeByIdAsync(int id)
        {
            if (id <= 0)
                return null;

            if (LocalTestDataStore.UseLocalTestData)
            {
                var p = LocalTestDataStore.ResponsiblePersons.FirstOrDefault(x => x.Id == id);
                return p == null ? null : new EmployeeApiDto { Id = p.Id, FullName = p.FullName };
            }

            var cached = _employeesCache.FirstOrDefault(e => e.Id == id);
            if (cached != null)
                return cached;

            var baseUrl = ExternalAuthConfig.BuildUrl(ExternalAuthConfig.EmployeeEndpoint);
            var url = $"{baseUrl}/{id}";

            var response = await _httpClient.GetAsync(url);
            if (!response.IsSuccessStatusCode)
                return null;

            var body = await response.Content.ReadAsStringAsync();
            var emp = JsonConvert.DeserializeObject<EmployeeApiDto>(body);
            if (emp == null || emp.Id != id)
                return null;
            if (_employeesCache.All(e => e.Id != emp.Id))
                _employeesCache.Add(emp);

            return emp;
        }

        public static async Task ApplyLookupsAsync(IEnumerable<EquipmentReadDto> equipments, bool forceRefresh = false)
        {
            var list = equipments.ToList();
            await EnsureLoadedAsync(forceRefresh);

            var roomsById = _roomsCache
                .Where(r => r.Id != 0)
                .GroupBy(r => r.Id)
                .ToDictionary(g => g.Key, g => g.First().Number);

            var employeesById = _employeesCache
                .Where(e => e.Id != 0)
                .GroupBy(e => e.Id)
                .ToDictionary(g => g.Key, g => g.First().FullName);

            foreach (var item in list)
            {
                if (item.CurrentRoomId.HasValue
                    && roomsById.TryGetValue(item.CurrentRoomId.Value, out var roomNumber)
                    && !string.IsNullOrWhiteSpace(roomNumber))
                {
                    item.CurrentRoomNumber = roomNumber;
                }
                else
                {
                    item.CurrentRoomNumber = "Не указана";
                }

                if (item.CurrentMolId is > 0)
                {
                    if (employeesById.TryGetValue(item.CurrentMolId.Value, out var fullName)
                        && !string.IsNullOrWhiteSpace(fullName))
                    {
                        item.CurrentMolFullName = fullName;
                    }
                    else
                    {
                        var fetched = await GetEmployeeByIdAsync(item.CurrentMolId.Value);
                        item.CurrentMolFullName = fetched != null && !string.IsNullOrWhiteSpace(fetched.FullName)
                            ? fetched.FullName
                            : "Не указан";
                    }
                }
                else
                {
                    item.CurrentMolFullName = "Не указан";
                }
            }
        }
    }
}
