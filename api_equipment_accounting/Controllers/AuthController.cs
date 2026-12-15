using System.Text.Json;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using api_equipment_accounting.Models;

namespace api_equipment_accounting.Controllers
{
    [Route("api/Authorisation")]
    [ApiController]
    [SwaggerTag("Авторизация")]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _config;
        private readonly IHttpClientFactory _httpFactory;

        public AuthController(IConfiguration config, IHttpClientFactory httpFactory)
        {
            _config = config;
            _httpFactory = httpFactory;
        }

        public class LoginRequest
        {
            public string Login { get; set; } = null!;
            public string Password { get; set; } = null!;
        }

        /// <summary>
        /// Вход в систему через внешний API
        /// </summary>
        [HttpPost("Login")]
        [SwaggerOperation(Summary = "Авторизация сотрудника")]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Login) || string.IsNullOrWhiteSpace(request.Password))
                return BadRequest(new { message = "Логин и пароль обязательны." });

            var client = _httpFactory.CreateClient("ExternalAuth");
            var endpoint = _config["ExternalAuth:EmployeeEndpoint"] ?? "/api/integration/employee";

            try
            {
                using var response = await client.PostAsJsonAsync(endpoint, new
                {
                    login = request.Login,
                    password = request.Password
                });

                if (!response.IsSuccessStatusCode)
                    return Unauthorized(new { message = "Неверный логин или пароль." });

                using var doc = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
                var root = doc.RootElement;

                var userId = ReadField(root, "userId", "id");
                var employeeId = ReadField(root, "employeeId", "employee_id");
                var login = ReadField(root, "login");
                var fullName = ReadField(root, "fullName", "full_name");
                var position = ReadField(root, "position");

                if (string.IsNullOrWhiteSpace(userId))
                    return StatusCode(StatusCodes.Status502BadGateway, "Некорректный ответ внешнего API.");

                return Ok(new
                {
                    userId = int.TryParse(userId, out var parsed) ? parsed : 0,
                    employeeId,
                    login,
                    fullName,
                    position
                });
            }
            catch (HttpRequestException)
            {
                return StatusCode(StatusCodes.Status503ServiceUnavailable, "Внешний API недоступен.");
            }
        }

        /// <summary>
        /// Получить список сотрудников (МОЛ) из внешнего API
        /// </summary>
        [HttpGet("Employees")]
        [SwaggerOperation(Summary = "Список сотрудников")]
        public async Task<IActionResult> GetEmployees()
        {
            var client = _httpFactory.CreateClient("ExternalAuth");
            var endpoint = _config["ExternalAuth:EmployeesEndpoint"] ?? "/api/integration/employees";

            try
            {
                using var response = await client.GetAsync(endpoint);

                if (!response.IsSuccessStatusCode)
                    return StatusCode((int)response.StatusCode, "Ошибка внешнего API при получении сотрудников.");

                var body = await response.Content.ReadAsStringAsync();
                return Content(body, "application/json");
            }
            catch (HttpRequestException)
            {
                return StatusCode(StatusCodes.Status503ServiceUnavailable, "Внешний API недоступен.");
            }
        }

        /// <summary>
        /// Получить список аудиторий из внешнего API
        /// </summary>
        [HttpGet("Rooms")]
        [SwaggerOperation(Summary = "Список аудиторий")]
        public async Task<IActionResult> GetRooms()
        {
            var client = _httpFactory.CreateClient("ExternalAuth");
            var endpoint = _config["ExternalAuth:RoomsEndpoint"] ?? "/api/Rooms";

            try
            {
                using var response = await client.GetAsync(endpoint);

                if (!response.IsSuccessStatusCode)
                    return StatusCode((int)response.StatusCode, "Ошибка внешнего API при получении аудиторий.");

                using var doc = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
                if (doc.RootElement.ValueKind != JsonValueKind.Array)
                    return StatusCode(StatusCodes.Status502BadGateway, "Некорректный ответ внешнего API.");

                var result = new List<object>();

                foreach (var el in doc.RootElement.EnumerateArray())
                {
                    var id = ReadField(el, "id");
                    var number = ReadField(el, "number", "name");

                    result.Add(new
                    {
                        id = int.TryParse(id, out var parsedId) ? parsedId : 0,
                        name = number
                    });
                }

                return Ok(result);
            }
            catch (HttpRequestException)
            {
                return StatusCode(StatusCodes.Status503ServiceUnavailable, "Внешний API недоступен.");
            }
        }

        private static string? ReadField(JsonElement element, params string[] names)
        {
            foreach (var name in names)
            {
                if (element.TryGetProperty(name, out var prop) && prop.ValueKind != JsonValueKind.Null)
                    return prop.ValueKind == JsonValueKind.String ? prop.GetString() : prop.ToString();
            }
            return null;
        }
    }
}
