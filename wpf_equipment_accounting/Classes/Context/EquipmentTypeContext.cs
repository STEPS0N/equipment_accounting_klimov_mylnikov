using models_library.Models.ModelsDTO;
using Newtonsoft.Json;
using System.Net.Http;
using System.Text;

namespace wpf_equipment_accounting.Classes.Context
{
    public class EquipmentTypeContext
    {
        static string url = ApiConfig.BaseUrl;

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

                if (response.IsSuccessStatusCode)
                    return true;

                if (response.StatusCode == System.Net.HttpStatusCode.Conflict)
                    throw new Exception("Такой тип уже существует");

                return false;
            }
        }

        public static async Task<bool> Update(int id, string name)
        {
            using (HttpClient client = new HttpClient())
            {
                var json = JsonConvert.SerializeObject(new { name });
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync(url + $"EquipmentTypes/{id}", content);

                if (response.IsSuccessStatusCode)
                    return true;

                if (response.StatusCode == System.Net.HttpStatusCode.Conflict)
                    throw new Exception("Такой тип уже существует");

                return false;
            }
        }
    }
}
