using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace models_library.Models.ModelsDTO
{
    public class MovementCreateDto
    {
        public int? UserId { get; set; }
        public int EquipmentId { get; set; }
        public int? NewRoomId { get; set; }
        public int? NewMolId { get; set; }
        public string? Basis { get; set; }
    }

    public class MovementReadDto
    {
        public long Id { get; set; }
        public int EquipmentId { get; set; }
        public int? OldRoomId { get; set; }
        public int? NewRoomId { get; set; }
        public int? OldMolId { get; set; }
        public int? NewMolId { get; set; }
        public string? Basis { get; set; }
        public DateTime MovedAt { get; set; }

        public string InventoryNumber { get; set; } = string.Empty;
        public string EquipmentName { get; set; } = string.Empty;
        public string OldRoomDisplay { get; set; } = "—";
        public string NewRoomDisplay { get; set; } = "—";
        public string OldMolDisplay { get; set; } = "—";
        public string NewMolDisplay { get; set; } = "—";
    }
}
