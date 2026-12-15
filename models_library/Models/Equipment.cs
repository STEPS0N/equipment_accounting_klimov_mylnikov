namespace models_library.Models
namespace api_equipment_accounting.Models
{
    public class Equipment
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string InventoryNumber { get; set; } = null!;
        public int? EquipmentTypeId { get; set; }
        public string? ImageUrl { get; set; }
        public ImageSource ImageSource { get; set; } = ImageSource.None;
        public string? Characteristics { get; set; }
        public int? CurrentRoomId { get; set; }
        public int? CurrentMolId { get; set; }
        public DateOnly? CommissionedAt { get; set; }
        public EquipmentStatus Status { get; set; } = EquipmentStatus.InUse;
        public string? Comment { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }


        public EquipmentType? EquipmentType { get; set; }
        public ICollection<EquipmentMovement> Movements { get; set; } = new List<EquipmentMovement>();
    }

    public enum EquipmentStatus
    {
        InUse,
        Reserve,
        WrittenOff
    }

    public enum ImageSource
    {
        None,
        Ai,
        User
    }
}
