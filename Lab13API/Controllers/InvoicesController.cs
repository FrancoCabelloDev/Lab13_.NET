using Lab13API.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lab13API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InvoicesController : ControllerBase
    {
        private readonly Lab13Context _context;

        public InvoicesController(Lab13Context context)
        {
            _context = context;
        }

        // GET: api/Invoices/search?customerName=Juan
        [HttpGet("search")]
        public IActionResult SearchByCustomerName([FromQuery] string? customerName)
        {
            try
            {
                var query = _context.Invoices
                    .Include(i => i.Customer)
                    .Where(i => i.Customer!.IsActive);

                if (!string.IsNullOrEmpty(customerName))
                    query = query.Where(i =>
                        i.Customer!.FirstName.Contains(customerName) ||
                        i.Customer!.LastName.Contains(customerName));

                var result = query
                    .OrderByDescending(i => i.Customer!.FirstName)
                    .Select(i => new
                    {
                        i.idInvoices,
                        i.InvoiceNumber,
                        i.Date,
                        i.Total,
                        Cliente = new
                        {
                            i.Customer!.idCustomers,
                            i.Customer.FirstName,
                            i.Customer.LastName,
                            i.Customer.DocumentNumber
                        }
                    }).ToList();

                if (!result.Any())
                    return Ok(new { mensaje = "No se encontraron facturas para ese cliente" });

                return Ok(result);
            }
            catch (Exception ex)
            {
                return Ok(new { mensaje = "Error al buscar facturas: " + ex.Message });
            }
        }
    }
}