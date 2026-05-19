using System.ComponentModel.DataAnnotations.Schema;

namespace APBD_task7.Models
{
    [Table(name: "ComponentTypes")]
    public class ComponentType
    {
        public int Id { get; set; }
        public string Abbreviation { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public IEnumerable<Component> Components { get; set; } = [];
    }
}
