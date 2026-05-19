using System.ComponentModel.DataAnnotations.Schema;

namespace APBD_task7.Models
{
    [Table(name: "PCs")]
    public class PC
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public double Weight { get; set; }
        public int Warranty { get; set; }
        public DateTime CreatedAt { get; set; }
        public int Stock { get; set; }

        public List<PCComponent> PCComponents { get; set; } = [];
    }
}
