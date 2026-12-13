namespace api_equipment_accounting.Models.ModelsDTO
{
    public class EquipmentUpdateDto
    {
        public string Name { get; set; } = null!;
        public int? EquipmentTypeId { get; set; }
        public string? Characteristics { get; set; }
        public DateOnly? CommissionedAt { get; set; }
        public string? ImageUrl { get; set; }
        public Models.ImageSource ImageSource { get; set; } = Models.ImageSource.None;
        public string? Comment { get; set; }
    }
}
