using Microsoft.EntityFrameworkCore.Diagnostics;
using System.ComponentModel.DataAnnotations.Schema;

namespace APBD_task7.Models
{
    [Table(name: "Components")]
    public class Component
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public ComponentManufacturer ComponentManufacturer { get; set; } = null!;
        public int ComponentManufacturerId { get; set; }
        public ComponentType ComponentType { get; set; } = null!;
        public int ComponentTypeId { get; set; }

        public List<PCComponent> PCComponents { get; set; } = [];
    }
}
