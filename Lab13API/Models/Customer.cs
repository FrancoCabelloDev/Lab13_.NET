using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lab13API.Models
{
    public class Customer
    {
        [Key]
        public int idCustomers { get; set; }

        [Required]
        [StringLength(45)]
        public string FirstName { get; set; } = string.Empty;

        [StringLength(45)]
        public string LastName { get; set; } = string.Empty;

        [StringLength(45)]
        public string DocumentNumber { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        // Navegación
        public ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
    }
}