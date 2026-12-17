using api_equipment_accounting.DbConfig;
using models_library.Models;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using Microsoft.EntityFrameworkCore;
using models_library.Models.ModelsDTO;

namespace api_equipment_accounting.Controllers
{
    [Route("api/EquipmentType")]
    [ApiController]
    [SwaggerTag("Справочник категорий и типов техники (бесперебойники, компьютеры и т.д.)")]
    public class EquipmentTypesController : ControllerBase
    {
        private readonly AppDbContext dbContext;

        public EquipmentTypesController(AppDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        /// <summary>
        /// Получить все типы оборудования
        /// </summary>
        /// <response code="200">Успешно.</response>
        /// <response code="204">Успешно, но реестр типов оборудования в базе данных пока пуст.</response>
        [HttpGet]
        [SwaggerOperation(Summary = "Получить все типы оборудования")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<ActionResult<IEnumerable<EquipmentTypeReadDto>>> GetAll()
        {
            var types = await dbContext.EquipmentTypes.ToListAsync();

            if (types == null || !types.Any())
            {
                return NoContent();
            }

            var result = types.Select(t => new EquipmentTypeReadDto
            {
                Id = t.Id,
                Name = t.Name
            }).ToList();

            return Ok(result);
        }

        /// <summary>
        /// Получить тип оборудования по ID
        /// </summary>
        /// <response code="200">Успешно.</response>
        /// <response code="404">Не найдено. Заданный тип оборудования по текущему ID не найден.</response>
        [HttpGet("{id}")]
        [SwaggerOperation(Summary = "Получить все типы оборудования")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<EquipmentTypeReadDto>> GetById(int id)
        {
            var type = await dbContext.EquipmentTypes.FindAsync(id);

            if (type == null)
            {
                return NotFound(new { message = $"Тип оборудования с ID {id} не найден" });
            }

            var result = new EquipmentTypeReadDto
            {
                Id = type.Id,
                Name = type.Name
            };

            return Ok(result);
        }

        /// <summary>
        /// Создать новый тип оборудования
        /// </summary>
        /// <response code="201">Успешно.</response>
        /// <response code="400">Ошибка.</response>
        [HttpPost("Add")]
        [SwaggerOperation(Summary = "Создать новый тип оборудования")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<EquipmentTypeReadDto>> Create(EquipmentTypeCreateDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                return BadRequest(new { message = "Название типа не может быть пустым." });
            }

            if (dto.Name.Length > 150)
            {
                return BadRequest(new { message = "Название типа не должно превышать 150 символов." });
            }

            if (await dbContext.EquipmentTypes.AnyAsync(t => t.Name == dto.Name))
            {
                return BadRequest(new { message = "Тип оборудования с таким названием уже существует." });
            }

            var type = new EquipmentType
            {
                Name = dto.Name.Trim()
            };

            dbContext.EquipmentTypes.Add(type);
            await dbContext.SaveChangesAsync();

            dbContext.AuditLogs.Add(new AuditLog
            {
                Action = "CREATE_TYPE",
                EntityType = "EquipmentType",
                EntityId = type.Id,
                UserId = dto.UserId,
                Details = $"Добавлен новый тип оборудования: {type.Name}",
                CreatedAt = DateTime.UtcNow
            });
            await dbContext.SaveChangesAsync();

            var result = new EquipmentTypeReadDto { Id = type.Id, Name = type.Name };

            return StatusCode(201, new { message = "Тип оборудования успешно добавлен", result });
        }

        /// <summary>
        /// Обновить тип оборудования по ID
        /// </summary>
        /// <response code="200">Успешно.</response>
        /// <response code="400">Ошибка.</response>
        /// <response code="404">Не найдено. Заданный тип оборудования по текущему ID не найден.</response>
        [HttpPut("Update/{id}")]
        [SwaggerOperation(Summary = "Обновить тип оборудования по ID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<EquipmentTypeReadDto>> Update(int id, EquipmentTypeCreateDto dto)
        {
            var type = await dbContext.EquipmentTypes.FindAsync(id);

            if (type == null)
            {
                return NotFound(new { message = $"Тип оборудования с ID {id} не найден" });
            }

            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                return BadRequest(new { message = "Название типа не может быть пустым." });
            }

            if (await dbContext.EquipmentTypes.AnyAsync(t => t.Name == dto.Name && t.Id != id))
            {
                return BadRequest(new { message = "Тип оборудования с таким названием уже существует." });
            }

            type.Name = dto.Name.Trim();
            await dbContext.SaveChangesAsync();

            dbContext.AuditLogs.Add(new AuditLog
            {
                Action = "UPDATE_TYPE",
                EntityType = "EquipmentType",
                EntityId = type.Id,
                UserId = dto.UserId,
                Details = $"Обновлен тип оборудования: {type.Name}",
                CreatedAt = DateTime.UtcNow
            });
            await dbContext.SaveChangesAsync();

            var result = new EquipmentTypeReadDto { Id = type.Id, Name = type.Name };
            return Ok(result);
        }

        /// <summary>
        /// Удалить тип оборудования по ID
        /// </summary>
        /// <response code="200">Успешно.</response>
        /// <response code="400">Ошибка.</response>
        /// <response code="404">Не найдено. Заданный тип оборудования по текущему ID не найден.</response>
        [HttpDelete("Delete/{id}")]
        [SwaggerOperation(Summary = "Удалить тип оборудования по ID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> Delete(int id, [FromQuery] int? userId)
        {
            var type = await dbContext.EquipmentTypes.FindAsync(id);

            if (type == null)
            {
                return NotFound(new { message = $"Тип оборудования с ID {id} не найден" });
            }

            if (await dbContext.Equipment.AnyAsync(e => e.EquipmentTypeId == id))
            {
                return BadRequest(new { message = "Нельзя удалить тип, так как к нему привязано оборудование в реестре." });
            }

            dbContext.EquipmentTypes.Remove(type);
            await dbContext.SaveChangesAsync();

            dbContext.AuditLogs.Add(new AuditLog
            {
                Action = "DELETE_TYPE",
                EntityType = "EquipmentType",
                EntityId = id,
                UserId = userId,
                Details = $"Удален тип оборудования: {type.Name}",
                CreatedAt = DateTime.UtcNow
            });
            await dbContext.SaveChangesAsync();

            return Ok(new { message = "Тип оборудования успешно удален" });
        }
    }
}
