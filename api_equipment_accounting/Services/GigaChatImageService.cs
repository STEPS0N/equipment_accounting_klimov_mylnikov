using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace api_equipment_accounting.Services
{
    public class GigaChatImageService
    {
        private static readonly string[] AllowedKeywords =
        {
            "компьютер", "ноутбук", "моноблок", "системный блок", "монитор", "проектор",
            "принтер", "мфу", "сканер", "клавиатура", "мышь", "роутер", "коммутатор",
            "сервер", "ибп", "кабель", "камера", "видеокамера", "микрофон", "колонк",
            "доска", "интерактив", "планшет", "телефон", "консоль", "приставка",
            "телевизор", "экран", "штатив", "штатив", "адаптер", "зарядн", "док-станц",
            "картридж", "тонер", "диск", "ssd", "hdd", "флеш", "осциллограф", "датчик",
            "станок", "лаборатор", "оборудован", "техник", "устройств", "прибор"
        };

        private readonly HttpClient _http;
        private readonly IConfiguration _config;
        private readonly IWebHostEnvironment _env;

        private string? _accessToken;
        private DateTime _tokenExpiresAt = DateTime.MinValue;
        private readonly SemaphoreSlim _tokenLock = new(1, 1);

        public GigaChatImageService(HttpClient http, IConfiguration config, IWebHostEnvironment env)
        {
            _http = http;
            _config = config;
            _env = env;
        }

        private async Task<string> GetAccessTokenAsync(CancellationToken ct)
        {
            if (!string.IsNullOrEmpty(_accessToken) && DateTime.UtcNow < _tokenExpiresAt)
                return _accessToken;

            await _tokenLock.WaitAsync(ct);
            try
            {
                if (!string.IsNullOrEmpty(_accessToken) && DateTime.UtcNow < _tokenExpiresAt)
                    return _accessToken;

                var authKey = _config["GigaChat:AuthorizationKey"]
                    ?? throw new InvalidOperationException("Не задан GigaChat:AuthorizationKey в appsettings.json");
                var scope = _config["GigaChat:Scope"] ?? "GIGACHAT_API_PERS";

                using var req = new HttpRequestMessage(HttpMethod.Post, "https://ngw.devices.sberbank.ru:9443/api/v2/oauth");
                req.Headers.Add("RqUID", Guid.NewGuid().ToString());
                req.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                req.Headers.Authorization = new AuthenticationHeaderValue("Basic", authKey);
                req.Content = new FormUrlEncodedContent(new[]
                {
                    new KeyValuePair<string, string>("scope", scope)
                });

                using var resp = await _http.SendAsync(req, ct);
                var json = await resp.Content.ReadAsStringAsync(ct);
                if (!resp.IsSuccessStatusCode)
                    throw new Exception($"Ошибка OAuth GigaChat ({resp.StatusCode}): {json}");

                using var doc = JsonDocument.Parse(json);
                _accessToken = doc.RootElement.GetProperty("access_token").GetString()!;

                _tokenExpiresAt = DateTime.UtcNow.AddMinutes(25);
                return _accessToken;
            }
            finally
            {
                _tokenLock.Release();
            }
        }

        public async Task<string> GenerateAndSaveImageAsync(string name, string? equipmentType, string? characteristics, CancellationToken ct = default)
        {
            if (!IsAllowedEquipmentRequest(name, equipmentType, characteristics))
                throw new InvalidOperationException("Запрос не относится к оборудованию/технике. Уточните наименование или тип.");

            var token = await GetAccessTokenAsync(ct);
            var model = _config["GigaChat:Model"] ?? "GigaChat-2";

            var promptParts = new List<string> { $"Нарисуй реалистичное студийное фото оборудования на светлом нейтральном фоне: {name}" };
            if (!string.IsNullOrWhiteSpace(equipmentType))
                promptParts.Add($"категория: {equipmentType}");
            if (!string.IsNullOrWhiteSpace(characteristics))
                promptParts.Add($"особенности: {characteristics}");

            var payload = new
            {
                model,
                function_call = "auto",
                messages = new object[]
                {
                    new
                    {
                        role = "system",
                        content = "Ты профессиональный предметный фотограф. Генерируй чёткие реалистичные изображения офисной и учебной техники на чистом светлом фоне без лишнего текста."
                    },
                    new
                    {
                        role = "user",
                        content = string.Join(", ", promptParts)
                    }
                }
            };

            using var chatReq = new HttpRequestMessage(HttpMethod.Post, "https://api.giga.chat/v1/chat/completions");
            chatReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            chatReq.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            chatReq.Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");

            using var chatResp = await _http.SendAsync(chatReq, ct);
            var chatJson = await chatResp.Content.ReadAsStringAsync(ct);
            if (!chatResp.IsSuccessStatusCode)
                throw new Exception($"Ошибка GigaChat completions ({chatResp.StatusCode}): {chatJson}");

            using var doc = JsonDocument.Parse(chatJson);
            var content = doc.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString() ?? string.Empty;

            var match = Regex.Match(content, @"<img[^>]+src=""([^""]+)""");
            if (!match.Success)
                throw new Exception($"GigaChat не вернул изображение. Ответ модели: {content}");

            var fileId = match.Groups[1].Value;

            using var fileReq = new HttpRequestMessage(HttpMethod.Get, $"https://api.giga.chat/v1/files/{fileId}/content");
            fileReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            fileReq.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/jpg"));

            using var fileResp = await _http.SendAsync(fileReq, ct);
            if (!fileResp.IsSuccessStatusCode)
            {
                var err = await fileResp.Content.ReadAsStringAsync(ct);
                throw new Exception($"Ошибка скачивания изображения ({fileResp.StatusCode}): {err}");
            }

            var bytes = await fileResp.Content.ReadAsByteArrayAsync(ct);

            var webRoot = _env.WebRootPath ?? Path.Combine(_env.ContentRootPath, "wwwroot");
            var folder = Path.Combine(webRoot, "images", "equipment");
            Directory.CreateDirectory(folder);

            var fileName = $"{Guid.NewGuid():N}.jpg";
            var fullPath = Path.Combine(folder, fileName);
            await File.WriteAllBytesAsync(fullPath, bytes, ct);

            return $"/images/equipment/{fileName}";
        }

        private static bool IsAllowedEquipmentRequest(string name, string? equipmentType, string? characteristics)
        {
            if (string.IsNullOrWhiteSpace(name))
                return false;

            var text = $"{name} {equipmentType} {characteristics}".ToLowerInvariant();

            if (text.Length > 400)
                return false;

            // запрет на явные не-технические запросы
            var forbidden = new[] { "человек", "животн", "кот", "собак", "еда", "машина", "автомоб", "дом", "природа", "пейзаж" };
            if (forbidden.Any(f => text.Contains(f)))
                return false;

            return AllowedKeywords.Any(k => text.Contains(k));
        }
    }
}
