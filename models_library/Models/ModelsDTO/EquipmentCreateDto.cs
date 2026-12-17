using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace models_library.Models.ModelsDTO
{
    public class EquipmentCreateDto
    {
        public int? UserId { get; set; }
        public string Name { get; set; } = null!;
        public string InventoryNumber { get; set; } = null!;
        public int? EquipmentTypeId { get; set; }
        public string? Characteristics { get; set; }
        public int? CurrentRoomId { get; set; }
        public int? CurrentMolId { get; set; }
        public DateOnly? CommissionedAt { get; set; }
        // Добавил статусы в классы DTO
        public string Status { get; set; } = null!;
        public string? ImageUrl { get; set; }
        public ImageSource ImageSource { get; set; } = ImageSource.None;
        public string? Comment { get; set; }
    }


    public class EquipmentReadDto
    {
        public int Id { get; set; }
        public int? UserId { get; set; }
        public string Name { get; set; } = null!;
        public string InventoryNumber { get; set; } = null!;
        public string? EquipmentTypeName { get; set; }
        public string? Characteristics { get; set; }
        public int? CurrentRoomId { get; set; }
        public int? CurrentMolId { get; set; }
        public DateOnly? CommissionedAt { get; set; }
        public string Status { get; set; } = null!;
        public string? ImageUrl { get; set; }
        public string? Comment { get; set; }

        public string CurrentRoomNumber { get; set; } = "Не указана";
        public string CurrentMolFullName { get; set; } = "Не указан";
    }
}
