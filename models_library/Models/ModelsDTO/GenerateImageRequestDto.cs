using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace models_library.Models.ModelsDTO
{
    public class GenerateImageRequestDto
    {
        public string Name { get; set; } = string.Empty;
        public string? EquipmentTypeName { get; set; }
        public string? Characteristics { get; set; }
    }

    public class GenerateImageResponseDto
    {
        public string ImageUrl { get; set; } = string.Empty;
    }
}
