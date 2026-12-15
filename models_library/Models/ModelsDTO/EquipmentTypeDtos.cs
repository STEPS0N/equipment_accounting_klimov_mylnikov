using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace models_library.Models.ModelsDTO
namespace api_equipment_accounting.Models.ModelsDTO
{
    public class EquipmentTypeCreateDto
    {
        public string Name { get; set; } = null!;
    }

    public class EquipmentTypeReadDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
    }
}
