using api_equipment_accounting.DbConfig;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using models_library.Models;
using Swashbuckle.AspNetCore.Annotations;
using System.Text;
using System.Text.Json;

namespace api_equipment_accounting.Controllers
{
    [Route("api/Authorisation")]
    [ApiController]
    [SwaggerTag("Авторизация")]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _config;
        private readonly IHttpClientFactory _httpFactory;
        private readonly AppDbContext dbContext;

        public AuthController(IConfiguration config, IHttpClientFactory httpFactory, AppDbContext dbContext)
        {
            _config = config;
            _httpFactory = httpFactory;
            this.dbContext = dbContext;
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

                if (string.IsNullOrWhiteSpace(userId) && string.IsNullOrWhiteSpace(employeeId))
                    return StatusCode(StatusCodes.Status502BadGateway, "Некорректный ответ внешнего API.");

                var roleKeyStr = !string.IsNullOrWhiteSpace(employeeId) ? employeeId : userId;
                var roleKey = int.TryParse(roleKeyStr, out var k) ? k : 0;

                var userRole = await dbContext.UserRoles.FirstOrDefaultAsync(x => x.UserId == roleKey);
                var role = userRole?.Role ?? "MOL";

                return Ok(new
                {
                    userId = roleKey,
                    employeeId = roleKey,
                    login,
                    fullName,
                    position,
                    role
                });
            }
            catch (HttpRequestException)
            {
                return StatusCode(StatusCodes.Status503ServiceUnavailable, "Внешний API недоступен.");
            }
        }

        /// <summary>
        /// Получить список сотрудников (МОЛ) из внешнего API с ролями
        /// </summary>
        [HttpGet("Employees")]
        [SwaggerOperation(Summary = "Список сотрудников с ролями")]
        public async Task<IActionResult> GetEmployees()
        {
            var client = _httpFactory.CreateClient("ExternalAuth");
            var endpoint = _config["ExternalAuth:EmployeesEndpoint"] ?? "/api/Employees";

            try
            {
                using var response = await client.GetAsync(endpoint);

                if (!response.IsSuccessStatusCode)
                    return StatusCode((int)response.StatusCode, "Ошибка внешнего API при получении сотрудников.");

                using var doc = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
                if (doc.RootElement.ValueKind != JsonValueKind.Array)
                    return StatusCode(StatusCodes.Status502BadGateway, "Некорректный ответ внешнего API.");

                var roles = await dbContext.UserRoles.ToListAsync();
                var result = new List<object>();

                foreach (var el in doc.RootElement.EnumerateArray())
                {
                    var id = ReadField(el, "id", "userId", "employeeId");
                    var fullName = ReadField(el, "fullName", "full_name");

                    if (!int.TryParse(id, out var parsedId) || parsedId == 0)
                        continue;

                    result.Add(new
                    {
                        id = parsedId,
                        fullName,
                        role = roles.FirstOrDefault(r => r.UserId == parsedId)?.Role ?? "MOL"
                    });
                }

                return Ok(result);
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
            var client = _httpFactory.CreateClient("ExternalRooms");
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

                    if (!int.TryParse(id, out var parsedId) || parsedId == 0)
                        continue;

                    result.Add(new
                    {
                        id = parsedId,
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

        /// <summary>
        /// Назначить роль сотруднику (Admin/MOL)
        /// </summary>
        [HttpPost("SetRole")]
        [SwaggerOperation(Summary = "Назначить роль (Admin/MOL)")]
        public async Task<IActionResult> SetRole(int userId, string role)
        {
            if (role != "Admin" && role != "MOL")
                return BadRequest(new { message = "Роль должна быть Admin или MOL." });

            var existing = await dbContext.UserRoles.FirstOrDefaultAsync(x => x.UserId == userId);
            if (existing == null)
                dbContext.UserRoles.Add(new UserRole { UserId = userId, Role = role });
            else
                existing.Role = role;

            await dbContext.SaveChangesAsync();
            return Ok(new { message = $"Роль для пользователя {userId} установлена: {role}" });
        }

        /// <summary>
        /// Список сотрудников и их ролей
        /// </summary>
        [HttpGet("Roles")]
        [SwaggerOperation(Summary = "Список сотрудников и их ролей")]
        public async Task<IActionResult> GetRoles()
        {
            var roles = await dbContext.UserRoles.ToListAsync();

            var client = _httpFactory.CreateClient("ExternalAuth");
            var endpoint = _config["ExternalAuth:EmployeesEndpoint"] ?? "/api/integration/employees";

            var employees = new List<(int Id, string FullName)>();

            try
            {
                using var response = await client.GetAsync(endpoint);
                if (response.IsSuccessStatusCode)
                {
                    using var doc = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
                    if (doc.RootElement.ValueKind == JsonValueKind.Array)
                    {
                        foreach (var el in doc.RootElement.EnumerateArray())
                        {
                            var id = ReadField(el, "id", "userId", "employeeId");
                            var fullName = ReadField(el, "fullName", "full_name");

                            if (int.TryParse(id, out var parsed))
                                employees.Add((parsed, fullName ?? ""));
                        }
                    }
                }
            }
            catch (HttpRequestException)
            {
                return StatusCode(StatusCodes.Status503ServiceUnavailable, "Внешний API недоступен.");
            }

            var result = employees.Select(e => new
            {
                e.Id,
                e.FullName,
                Role = roles.FirstOrDefault(r => r.UserId == e.Id)?.Role ?? "MOL"
            });

            return Ok(result);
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
