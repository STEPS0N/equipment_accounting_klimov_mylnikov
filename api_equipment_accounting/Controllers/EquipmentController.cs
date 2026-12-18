using System.Text.RegularExpressions;
using api_equipment_accounting.DbConfig;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Swashbuckle.AspNetCore.Annotations;
using models_library.Models.ModelsDTO;
using models_library.Models;
using api_equipment_accounting.Services;

namespace api_equipment_accounting.Controllers
{
    [Route("api/Equipment")]
    [ApiController]
    [SwaggerTag("Управление реестром, карточками и характеристиками оборудования")]
    public class EquipmentController : ControllerBase
    {
        private readonly AppDbContext dbContext;

        public EquipmentController(AppDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        /// <summary>
        /// Получить всё оборудование
        /// </summary>
        /// <response code="200">Успешно. Список оборудования получен.</response>
        /// <response code="204">Успешно, но реестр оборудования в базе данных пока пуст.</response>
        [HttpGet]
        [SwaggerOperation(Summary = "Получить всё оборудование")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<ActionResult<IEnumerable<EquipmentReadDto>>> GetAll()
        {
            var equipment = await dbContext.Equipment
                .Include(e => e.EquipmentType)
                .ToListAsync();

            var result = equipment.Select(e => new EquipmentReadDto
            {
                Id = e.Id,
                Name = e.Name,
                InventoryNumber = e.InventoryNumber,
                EquipmentTypeName = e.EquipmentType?.Name,
                Characteristics = e.Characteristics,
                CurrentRoomId = e.CurrentRoomId,
                CurrentMolId = e.CurrentMolId,
                CommissionedAt = e.CommissionedAt,
                Status = e.Status.ToString(),
                ImageUrl = e.ImageUrl,
                Comment = e.Comment
            }).ToList();

            return Ok(result);
        }

        /// <summary>
        /// Получить оборудование по ID
        /// </summary>
        /// <response code="200">Успешно. Оборудование по ID получено.</response>
        /// <response code="404">Ошибка. Оборудование по заданнаму ID не найдено.</response>
        [HttpGet("{id}")]
        [SwaggerOperation(Summary = "Получить оборудование по ID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<EquipmentReadDto>> GetById(int id)
        {
            var equipment = await dbContext.Equipment
                .Include(e => e.EquipmentType)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (equipment == null)
            {
                return NotFound(new { message = $"Оборудование с ID {id} не найдено" });
            }

            var result = new EquipmentReadDto
            {
                Id = equipment.Id,
                Name = equipment.Name,
                InventoryNumber = equipment.InventoryNumber,
                EquipmentTypeName = equipment.EquipmentType?.Name,
                Characteristics = equipment.Characteristics,
                CurrentRoomId = equipment.CurrentRoomId,
                CurrentMolId = equipment.CurrentMolId,
                CommissionedAt = equipment.CommissionedAt,
                Status = equipment.Status.ToString(),
                ImageUrl = equipment.ImageUrl,
                Comment = equipment.Comment
            };

            return Ok(result);
        }

        /// <summary>
        /// Найти оборудование по инвентарному номеру (для WPF)
        /// </summary>
        [HttpGet("search/{inventoryNumber}")]
        [SwaggerOperation(Summary = "Поиск по инвентарному номеру")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<EquipmentReadDto>> SearchByInventoryNumber(string inventoryNumber)
        {
            var eq = await dbContext.Equipment
                .Include(e => e.EquipmentType)
                .FirstOrDefaultAsync(e => e.InventoryNumber == inventoryNumber);

            if (eq == null)
                return NotFound(new { message = "Оборудование не найдено" });

            var result = new EquipmentReadDto
            {
                Id = eq.Id,
                Name = eq.Name,
                InventoryNumber = eq.InventoryNumber,
                EquipmentTypeName = eq.EquipmentType?.Name,
                Characteristics = eq.Characteristics,
                CurrentRoomId = eq.CurrentRoomId,
                CurrentMolId = eq.CurrentMolId,
                CommissionedAt = eq.CommissionedAt,
                Status = eq.Status.ToString(),
                ImageUrl = eq.ImageUrl,
                Comment = eq.Comment
            };

            return Ok(result);
        }

        /// <summary>
        /// Создать новое оборудование
        /// </summary>
        /// <response code="201">Успешно. Оборудование добавлено в реестр.</response>
        /// <response code="400">Ошибка.</response>
        [HttpPost("Add")]
        [SwaggerOperation(Summary = "Создать новое оборудование")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<EquipmentReadDto>> Create(EquipmentCreateDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name) || string.IsNullOrWhiteSpace(dto.InventoryNumber))
            {
                return BadRequest(new { message = "Название и инвентарный номер не могут быть пустыми." });
            }

            if (!Regex.IsMatch(dto.InventoryNumber, @"^INV-\d{1,6}$"))
            {
                return BadRequest(new { message = "Инвентарный номер должен быть в формате INV- и до 6 цифр." });
            }

            if (dto.CurrentMolId is <= 0)
                return BadRequest(new { message = "ID МОЛ должен быть положительным." });

            if (dto.Name.Length > 200)
            {
                return BadRequest(new { message = "Название не должно превышать 200 символов." });
            }

            if (await dbContext.Equipment.AnyAsync(e => e.InventoryNumber == dto.InventoryNumber))
            {
                return BadRequest(new { message = "Оборудование с таким инвентарным номером уже существует." });
            }

            if (dto.EquipmentTypeId.HasValue && !await dbContext.EquipmentTypes.AnyAsync(t => t.Id == dto.EquipmentTypeId.Value))
            {
                return BadRequest(new { message = "Указанный тип оборудования не найден в справочнике." });
            }

            var equipment = new Equipment
            {
                Name = dto.Name,
                InventoryNumber = dto.InventoryNumber,
                EquipmentTypeId = dto.EquipmentTypeId,
                Characteristics = dto.Characteristics,
                CurrentRoomId = dto.CurrentRoomId,
                CurrentMolId = dto.CurrentMolId,
                CommissionedAt = dto.CommissionedAt,
                Status = Enum.TryParse<EquipmentStatus>(dto.Status, true, out var st) ? st : EquipmentStatus.InUse,
                ImageUrl = dto.ImageUrl,
                ImageSource = dto.ImageSource,
                Comment = dto.Comment
            };

            dbContext.Equipment.Add(equipment);
            await dbContext.SaveChangesAsync();

            if (dto.CurrentRoomId.HasValue || dto.CurrentMolId.HasValue)
            {
                dbContext.EquipmentMovements.Add(new EquipmentMovement
                {
                    EquipmentId = equipment.Id,
                    OldRoomId = null,
                    NewRoomId = dto.CurrentRoomId,
                    OldMolId = null,
                    NewMolId = dto.CurrentMolId,
                    Basis = "Первичное закрепление при создании",
                    MovedAt = DateTime.UtcNow
                });
                await dbContext.SaveChangesAsync();
            }

            dbContext.AuditLogs.Add(new AuditLog
            {
                Action = "CREATE_EQUIPMENT",
                EntityType = "Equipment",
                EntityId = equipment.Id,
                UserId = dto.UserId,
                Details = $"Добавлено оборудование: {equipment.Name} (Инв: {equipment.InventoryNumber})",
                CreatedAt = DateTime.UtcNow
            });
            await dbContext.SaveChangesAsync();

            var result = new EquipmentReadDto
            {
                Id = equipment.Id,
                Name = equipment.Name,
                InventoryNumber = equipment.InventoryNumber,
                EquipmentTypeName = equipment.EquipmentType?.Name,
                Characteristics = equipment.Characteristics,
                CurrentRoomId = equipment.CurrentRoomId,
                CurrentMolId = equipment.CurrentMolId,
                CommissionedAt = equipment.CommissionedAt,
                Status = equipment.Status.ToString(),
                ImageUrl = equipment.ImageUrl,
                Comment = equipment.Comment
            };

            return StatusCode(201, new { message = "Оборудование успешно добавлено", result });
        }

        /// <summary>
        /// Обновить данные оборудования по ID
        /// </summary>
        /// <response code="200">Успешно. Данные обновлены.</response>
        /// <response code="400">Ошибка. Неверные данные.</response>
        /// <response code="404">Ошибка. Оборудование не найдено.</response>
        [HttpPut("Update/{id}")]
        [SwaggerOperation(Summary = "Обновить данные оборудования по ID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<EquipmentReadDto>> Update(int id, EquipmentUpdateDto dto)
        {
            var equipment = await dbContext.Equipment
                .Include(e => e.EquipmentType)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (equipment == null)
            {
                return NotFound(new { message = $"Оборудование с ID {id} не найдено" });
            }

            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                return BadRequest(new { message = "Название оборудования не может быть пустым." });
            }

            if (dto.CurrentMolId is <= 0)
                return BadRequest(new { message = "ID МОЛ должен быть положительным." });

            if (dto.Name.Length > 200)
            {
                return BadRequest(new { message = "Название не должно превышать 200 символов." });
            }

            if (dto.EquipmentTypeId.HasValue && !await dbContext.EquipmentTypes.AnyAsync(t => t.Id == dto.EquipmentTypeId.Value))
            {
                return BadRequest(new { message = "Указанный тип оборудования не найден в справочнике." });
            }

            int? oldRoomId = equipment.CurrentRoomId;
            int? oldMolId = equipment.CurrentMolId;

            equipment.Name = dto.Name.Trim();
            equipment.EquipmentTypeId = dto.EquipmentTypeId;
            equipment.Characteristics = dto.Characteristics;
            equipment.CommissionedAt = dto.CommissionedAt;
            if (!string.IsNullOrWhiteSpace(dto.Status) && Enum.TryParse<EquipmentStatus>(dto.Status, true, out var st))
                equipment.Status = st;
            equipment.ImageUrl = dto.ImageUrl;
            equipment.ImageSource = dto.ImageSource;
            equipment.Comment = dto.Comment;
            equipment.CurrentRoomId = dto.CurrentRoomId;
            equipment.CurrentMolId = dto.CurrentMolId;
            equipment.UpdatedAt = DateTime.UtcNow;

            if (oldRoomId != dto.CurrentRoomId || oldMolId != dto.CurrentMolId)
            {
                dbContext.EquipmentMovements.Add(new EquipmentMovement
                {
                    EquipmentId = equipment.Id,
                    OldRoomId = oldRoomId,
                    NewRoomId = dto.CurrentRoomId,
                    OldMolId = oldMolId,
                    NewMolId = dto.CurrentMolId,
                    Basis = "Изменение через карточку оборудования",
                    MovedAt = DateTime.UtcNow
                });
            }

            await dbContext.SaveChangesAsync();

            dbContext.AuditLogs.Add(new AuditLog
            {
                Action = "UPDATE_EQUIPMENT",
                EntityType = "Equipment",
                EntityId = equipment.Id,
                UserId = dto.UserId,
                Details = $"Обновлены данные оборудования: {equipment.Name}",
                CreatedAt = DateTime.UtcNow
            });
            await dbContext.SaveChangesAsync();

            var result = new EquipmentReadDto
            {
                Id = equipment.Id,
                Name = equipment.Name,
                InventoryNumber = equipment.InventoryNumber,
                EquipmentTypeName = equipment.EquipmentType?.Name,
                Characteristics = equipment.Characteristics,
                CurrentRoomId = equipment.CurrentRoomId,
                CurrentMolId = equipment.CurrentMolId,
                CommissionedAt = equipment.CommissionedAt,
                Status = equipment.Status.ToString(),
                ImageUrl = equipment.ImageUrl,
                Comment = equipment.Comment
            };

            return Ok(new { message = "Оборудование успешно обновлено", result });
        }

        /// <summary>
        /// Удалить оборудование по ID
        /// </summary>
        /// <response code="200">Успешно.</response>
        /// <response code="404">Не найдено. Заданное оборудования по текущему ID не найдено.</response>
        [HttpDelete("Delete/{id}")]
        [SwaggerOperation(Summary = "Удалить оборудование по ID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> Delete(int id, [FromQuery] int? userId)
        {
            // Добавил id пользователя в запрос для просмотра кто удалил в логировании

            var equipment = await dbContext.Equipment.FindAsync(id);

            if (equipment == null)
            {
                return NotFound(new { message = $"Оборудование с ID {id} не найдено" });
            }

            string equipmentName = equipment.Name;
            string equipmentInv = equipment.InventoryNumber;

            dbContext.Equipment.Remove(equipment);
            await dbContext.SaveChangesAsync();

            dbContext.AuditLogs.Add(new AuditLog
            {
                Action = "DELETE_EQUIPMENT",
                EntityType = "Equipment",
                EntityId = id,
                UserId = userId,
                Details = $"Удалено оборудование: {equipmentName} (Инв: {equipmentInv})",
                CreatedAt = DateTime.UtcNow
            });
            await dbContext.SaveChangesAsync();

            return Ok(new { message = "Оборудование успешно удалено" });
        }

        // Добавил endpoint для возврата ответа об оборудовании при сканировании qr

        /// <summary>
        /// Получение информации по QR
        /// </summary>
        /// <response code="200">Успешно.</response>
        /// <response code="404">Не найдено. Заданное оборудования по текущему ID не найдено.</response>
        [HttpGet("view/{inventoryNumber}")]
        [SwaggerOperation(Summary = "HTML-страница оборудования для QR")]
        public async Task<IActionResult> ViewByInventoryNumber(string inventoryNumber)
        {
            var eq = await dbContext.Equipment
                .Include(e => e.EquipmentType)
                .FirstOrDefaultAsync(e => e.InventoryNumber == inventoryNumber);

            if (eq == null)
                return Content("<h2>Оборудование не найдено</h2>", "text/html; charset=utf-8");

            var imgHtml = string.IsNullOrEmpty(eq.ImageUrl)
                ? ""
                : $"<img src='{eq.ImageUrl}' style='width:100%;border-radius:10px;margin-bottom:15px;' />";

            var html = $@"
                <html>
                <head><meta charset='utf-8'><meta name='viewport' content='width=device-width, initial-scale=1.0'></head>
                <body style='font-family:Arial;padding:20px;background:#f4f4f9;'>
                  <div style='background:#fff;padding:20px;border-radius:10px;box-shadow:0 2px 5px rgba(0,0,0,0.2);'>
                    {imgHtml}
                    <h2>{eq.Name}</h2>
                    <p><b>Инв. номер:</b> {eq.InventoryNumber}</p>
                    <p><b>Тип:</b> {eq.EquipmentType?.Name ?? "Не указан"}</p>
                    <p><b>Характеристики:</b> {eq.Characteristics ?? "Нет данных"}</p>
                    <p><b>Статус:</b> {eq.Status}</p>
                  </div>
                </body>
                </html>";

            return Content(html, "text/html; charset=utf-8");
        }


        /// <summary>
        /// Генерация фото
        /// </summary>
        /// <response code="200">Успешно.</response>
        /// <response code="500">Ошибка сервера. Картинка не сгенерирована.</response>
        [HttpPost("GenerateImage")]
        [SwaggerOperation(Summary = "Генерация картинки для оборудования")]
        public async Task<IActionResult> GenerateImage([FromBody] GenerateImageRequestDto dto, [FromServices] GigaChatImageService gigaChat, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                return BadRequest("Укажите наименование оборудования для генерации фото.");

            try
            {
                var relativePath = await gigaChat.GenerateAndSaveImageAsync(
                    dto.Name, dto.EquipmentTypeName, dto.Characteristics, ct);

                var fullUrl = $"{Request.Scheme}://{Request.Host}{relativePath}";
                return Ok(new { imageUrl = fullUrl });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }


        /// <summary>
        /// Загрузка фото оборудования с ПК
        /// </summary>
        [HttpPost("UploadImage")]
        [SwaggerOperation(Summary = "Загрузка фото оборудования с ПК")]
        public async Task<IActionResult> UploadImage(
            IFormFile file,
            [FromServices] IWebHostEnvironment env,
            CancellationToken ct)
        {
            if (file == null || file.Length == 0)
                return BadRequest("Файл не выбран.");

            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            var allowed = new[] { ".jpg", ".jpeg", ".png", ".webp" };
            if (!allowed.Contains(ext))
                return BadRequest("Допустимы только изображения: .jpg, .jpeg, .png, .webp");

            if (file.Length > 10 * 1024 * 1024)
                return BadRequest("Размер файла не должен превышать 10 МБ.");

            var webRoot = env.WebRootPath ?? Path.Combine(env.ContentRootPath, "wwwroot");
            var folder = Path.Combine(webRoot, "images", "equipment");
            Directory.CreateDirectory(folder);

            var fileName = $"{Guid.NewGuid():N}{ext}";
            var fullPath = Path.Combine(folder, fileName);

            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(stream, ct);
            }

            var fullUrl = $"{Request.Scheme}://{Request.Host}/images/equipment/{fileName}";
            return Ok(new { imageUrl = fullUrl });
        }
    }
}
