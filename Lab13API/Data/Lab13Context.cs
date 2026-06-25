using Lab13API.Models;
using Microsoft.EntityFrameworkCore;

namespace Lab13API.Data
{
    public class Lab13Context : DbContext
    {
        public Lab13Context(DbContextOptions<Lab13Context> options) : base(options) { }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<Detail> Details { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Relación Invoice → Customer
            modelBuilder.Entity<Invoice>()
                .HasOne(i => i.Customer)
                .WithMany(c => c.Invoices)
                .HasForeignKey(i => i.Customers_idCustomers);

            // Relación Detail → Invoice
            modelBuilder.Entity<Detail>()
                .HasOne(d => d.Invoice)
                .WithMany(i => i.Details)
                .HasForeignKey(d => d.Invoices_idInvoices);

            // Relación Detail → Product
            modelBuilder.Entity<Detail>()
                .HasOne(d => d.Product)
                .WithMany(p => p.Details)
                .HasForeignKey(d => d.Products_idProducts);
        }
    }
}