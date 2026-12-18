using api_equipment_accounting.DbConfig;
using models_library.Models;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using Microsoft.EntityFrameworkCore;
using models_library.Models.ModelsDTO;

namespace api_equipment_accounting.Controllers
{
    [Route("api/EquipmentMovements")]
    [ApiController]
    [SwaggerTag("Просмотр перемещений оборудования")]
    public class EquipmentMovementsController : ControllerBase
    {
        private readonly AppDbContext dbContext;

        public EquipmentMovementsController(AppDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        /// <summary>
        /// Зафиксировать перемещение (сменить аудиторию или МОЛ)
        /// </summary>
        /// <response code="200">Успешно.</response>
        /// <response code="400">Ошибка.</response>
        [HttpPost]
        [SwaggerOperation(Summary = "Зафиксировать перемещение (сменить аудиторию или МОЛ)")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateMovement(MovementCreateDto dto)
        {
            var equipment = await dbContext.Equipment.FirstOrDefaultAsync(e => e.Id == dto.EquipmentId);
            if (equipment == null)
            {
                return BadRequest(new { message = "Оборудование с таким ID не найдено." });
            }

            if (dto.NewMolId is <= 0)
                return BadRequest(new { message = "ID МОЛ должен быть положительным." });

            if (dto.NewRoomId == null && dto.NewMolId == null)
            {
                return BadRequest(new { message = "Необходимо указать новую аудиторию или нового МОЛ." });
            }

            var movement = new EquipmentMovement
            {
                EquipmentId = equipment.Id,
                OldRoomId = equipment.CurrentRoomId,
                NewRoomId = dto.NewRoomId,
                OldMolId = equipment.CurrentMolId,
                NewMolId = dto.NewMolId,
                Basis = dto.Basis,
                MovedAt = DateTime.UtcNow
            };
            dbContext.EquipmentMovements.Add(movement);

            equipment.CurrentRoomId = dto.NewRoomId;
            equipment.CurrentMolId = dto.NewMolId;
            equipment.UpdatedAt = DateTime.UtcNow;

            await dbContext.SaveChangesAsync();

            dbContext.AuditLogs.Add(new AuditLog
            {
                Action = "MOVE_EQUIPMENT",
                EntityType = "Equipment",
                EntityId = dto.EquipmentId,
                UserId = dto.UserId,
                Details = $"Оборудование перемещено. Новая аудитория ID: {dto.NewRoomId}, Новый МОЛ ID: {dto.NewMolId}. Основание: {dto.Basis}",
                CreatedAt = DateTime.UtcNow
            });
            await dbContext.SaveChangesAsync();

            return Ok(new { message = "Перемещение успешно зафиксировано" });
        }

        /// <summary>
        /// Узнать, где сейчас лежит оборудование
        /// </summary>
        /// <response code="200">Успешно.</response>
        /// <response code="404">Не найдено.</response>
        [HttpGet("{equipmentId}/current-location")]
        [SwaggerOperation(Summary = "Текущее местоположение оборудования")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetCurrentLocation(int equipmentId)
        {
            var lastMove = await dbContext.EquipmentMovements
                .Where(m => m.EquipmentId == equipmentId)
                .OrderByDescending(m => m.MovedAt)
                .FirstOrDefaultAsync();

            if (lastMove == null)
                return NotFound(new { message = "Оборудование еще ни разу не перемещалось." });

            return Ok(new
            {
                EquipmentId = equipmentId,
                CurrentRoomId = lastMove.NewRoomId,
                CurrentMolId = lastMove.NewMolId,
                LastMovedAt = lastMove.MovedAt
            });
        }

        /// <summary>
        /// Получить полную историю перемещений оборудования
        /// </summary>
        /// <response code="200">Успешно.</response>
        /// <response code="204">Успешно, но история перемещений текущего оборудования не найдено</response>
        [HttpGet("{equipmentId}/history")]
        [SwaggerOperation(Summary = "Получить полную историю перемещений оборудования")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> GetHistory(int equipmentId)
        {
            var history = await dbContext.EquipmentMovements
                .Where(m => m.EquipmentId == equipmentId)
                .OrderByDescending(m => m.MovedAt)
                .Select(m => new
                {
                    m.Id,
                    m.OldRoomId,
                    m.NewRoomId,
                    m.OldMolId,
                    m.NewMolId,
                    m.Basis,
                    m.MovedAt
                })
                .ToListAsync();

            if (history == null || !history.Any())
            {
                return NoContent();
            }

            return Ok(history);
        }
    }
}
