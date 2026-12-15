namespace api_equipment_accounting.Models
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace models_library.Models
{
    public class EquipmentMovement
    {
        public long Id { get; set; }
        public int EquipmentId { get; set; }
        public int? OldRoomId { get; set; }
        public int? NewRoomId { get; set; }
        public int? OldMolId { get; set; }
        public int? NewMolId { get; set; }
        public string? Basis { get; set; }
        public DateTime MovedAt { get; set; }


        public Equipment Equipment { get; set; } = null!;
    }
}
