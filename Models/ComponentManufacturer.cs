using System.ComponentModel.DataAnnotations.Schema;

namespace APBD_task7.Models
{
    [Table(name: "ComponentManufacturers")]
    public class ComponentManufacturer
    {
        public int Id { get; set; }
        public string Abbreviation { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public DateOnly FoundationDate { get; set; }
        public IEnumerable<Component> Components { get; set; } = [];
    }
}
