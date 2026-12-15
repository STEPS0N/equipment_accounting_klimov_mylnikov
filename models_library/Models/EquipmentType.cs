namespace api_equipment_accounting.Models
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace models_library.Models
{
    public class EquipmentType
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;

        public ICollection<Equipment> Equipment { get; set; } = new List<Equipment>();
    }
}
