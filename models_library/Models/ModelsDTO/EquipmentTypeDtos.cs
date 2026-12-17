using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace models_library.Models.ModelsDTO
{
    // Для понимания кто сделал запрос (удаление, редактирование и создание) добавил UserId, так же как и в остальных сущностях

    public class EquipmentTypeCreateDto
    {
        public int? UserId { get; set; }
        public string Name { get; set; } = null!;
    }

    public class EquipmentTypeReadDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
    }
}
