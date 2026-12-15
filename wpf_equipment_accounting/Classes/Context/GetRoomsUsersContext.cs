using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace wpf_equipment_accounting.Classes.Context
{
    public class GetRoomsUsersContext
    {
        public class RoomDto
        {
            public int Id { get; set; }
            public string Name { get; set; } = "";
        }

        public class EmployeeDto
        {
            public int Id { get; set; }
            public string FullName { get; set; } = "";
        }

        public class ExternalContext
        {
            private static string url => ApiConfig.BaseUrl;

            public static async Task<List<RoomDto>?> GetRooms()
            {
                using var client = new HttpClient();
                var response = await client.GetAsync(url + "Authorisation/Rooms");
                var body = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                    return JsonConvert.DeserializeObject<List<RoomDto>>(body);

                throw new Exception($"Ошибка получения аудиторий: {(int)response.StatusCode} — {body}");
            }

            public static async Task<List<EmployeeDto>?> GetEmployees()
            {
                using var client = new HttpClient();
                var response = await client.GetAsync(url + "Authorisation/Employees");
                var body = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                    return JsonConvert.DeserializeObject<List<EmployeeDto>>(body);

                throw new Exception($"Ошибка получения сотрудников: {(int)response.StatusCode} — {body}");
            }
        }
    }
}
