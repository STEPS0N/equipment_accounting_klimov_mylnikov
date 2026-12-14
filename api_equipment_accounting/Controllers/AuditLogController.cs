using api_equipment_accounting.DbConfig;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Swashbuckle.AspNetCore.Annotations;

namespace api_equipment_accounting.Controllers
{
    [Route("api/AuditLog")]
    [ApiController]
    [SwaggerTag("Журнал аудита и системные события")]
    public class AuditLogController : ControllerBase
    {
        private readonly AppDbContext dbContext;
        public AuditLogController(AppDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        /// <summary>
        /// Получить последние 200 записей журнала
        /// </summary>
        /// <response code="200">Успешно. Журнал получен.</response>
        [HttpGet]
        [SwaggerOperation(Summary = "Получить журнал аудита")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetLogs()
        {
            var logs = await dbContext.AuditLogs
                .OrderByDescending(l => l.CreatedAt)
                .Take(200)
                .ToListAsync();

            return Ok(logs);
        }
    }
}
