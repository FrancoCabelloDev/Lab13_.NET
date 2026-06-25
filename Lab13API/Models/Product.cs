using System.ComponentModel.DataAnnotations;

namespace Lab13API.Models
{
    public class Product
    {
        [Key]
        public int idProducts { get; set; }

        [Required]
        [StringLength(45)]
        public string Name { get; set; } = string.Empty;

        public float Price { get; set; }

        public bool IsActive { get; set; } = true;

        // Navegación
        public ICollection<Detail> Details { get; set; } = new List<Detail>();
    }
}