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
        private readonly string _externalUrl = "http://10.111.66.23:5000/api/integration/employee";

        /// <summary>
        /// Вход в систему через внешний сервис
        /// </summary>
        /// <response code="200">Успешно.</response>
        /// <response code="401">Неверный логин или пароль.</response>
        /// <response code="500">Ошибка сервера.</response>
        [HttpPost("login")]
        [SwaggerOperation(Summary = "Авторизация")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            try
            {
                using HttpClient client = new HttpClient();

                var jsonBody = JsonSerializer.Serialize(new
                {
                    login = request.Login, password = request.Password
                });
                var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

                using HttpRequestMessage httpRequest = new HttpRequestMessage(HttpMethod.Post, _externalUrl);
                httpRequest.Content = content;

                var response = await client.SendAsync(httpRequest);

                if (response.IsSuccessStatusCode)
                {
                    string result = await response.Content.ReadAsStringAsync();
                    return Content(result, "application/json");
                }

                return Unauthorized(new { message = "Неверный логин или пароль" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Ошибка подключения к сервису авторизации: " + ex.Message });
            }
        }
    }
}
