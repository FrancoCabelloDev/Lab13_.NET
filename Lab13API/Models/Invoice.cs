using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lab13API.Models
{
    public class Invoice
    {
        [Key]
        public int idInvoices { get; set; }

        // FK → Customers
        public int Customers_idCustomers { get; set; }

        [ForeignKey("Customers_idCustomers")]
        public Customer? Customer { get; set; }

        public DateTime Date { get; set; }

        [StringLength(45)]
        public string InvoiceNumber { get; set; } = string.Empty;

        public float Total { get; set; }

        // Navegación
        public ICollection<Detail> Details { get; set; } = new List<Detail>();
    }
}