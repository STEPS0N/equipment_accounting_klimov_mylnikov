using System.Text.RegularExpressions;
using api_equipment_accounting.DbConfig;
using api_equipment_accounting.Models;
using api_equipment_accounting.Models.ModelsDTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Swashbuckle.AspNetCore.Annotations;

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

            if (equipment == null || !equipment.Any())
            {
                return Ok(new { message = "Реестр оборудования пока пуст. Добавьте первую единицу техники." });
            }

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

            if (!Regex.IsMatch(dto.InventoryNumber, @"^[a-zA-Z0-9\-]{3,20}$"))
            {
                return BadRequest(new { message = "Инвентарный номер должен содержать от 3 до 20 символов (только латинские буквы, цифры и дефис)." });
            }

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
        public async Task<ActionResult> Delete(int id)
        {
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
                Details = $"Удалено оборудование: {equipmentName} (Инв: {equipmentInv})",
                CreatedAt = DateTime.UtcNow
            });
            await dbContext.SaveChangesAsync();

            return Ok(new { message = "Оборудование успешно удалено" });
        }
    }
}
