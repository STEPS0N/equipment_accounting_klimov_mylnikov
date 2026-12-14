namespace api_equipment_accounting.Models
{
    public class EquipmentType
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;

        public ICollection<Equipment> Equipment { get; set; } = new List<Equipment>();
    }
}
