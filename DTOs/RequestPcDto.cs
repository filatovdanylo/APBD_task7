using System.ComponentModel.DataAnnotations;

namespace APBD_task7.DTOs
{
    public class RequestPcDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        [Range(0.1, double.MaxValue)]
        public double Weight { get; set; }

        [Range(1, int.MaxValue)]
        public int Warranty { get; set; }

        [Required]
        public DateTime? CreatedAt { get; set; }

        [Range(0, int.MaxValue)]
        public int Stock { get; set; }
    }
}
