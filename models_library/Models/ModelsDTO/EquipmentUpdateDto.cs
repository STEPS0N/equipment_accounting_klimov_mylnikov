namespace api_equipment_accounting.Models.ModelsDTO
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace models_library.Models.ModelsDTO
{
    public class EquipmentUpdateDto
    {
        public int? UserId { get; set; }
        public string Name { get; set; } = null!;
        public int? EquipmentTypeId { get; set; }
        public int? UserId { get; set; }
        public string? Characteristics { get; set; }
        public int? CurrentRoomId { get; set; }
        public int? CurrentMolId { get; set; }
        public DateOnly? CommissionedAt { get; set; }
        public string? ImageUrl { get; set; }
        public Models.ImageSource ImageSource { get; set; } = Models.ImageSource.None;
        public string? Comment { get; set; }
    }
}
