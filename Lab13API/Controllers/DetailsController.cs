using Lab13API.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lab13API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DetailsController : ControllerBase
    {
        private readonly Lab13Context _context;

        public DetailsController(Lab13Context context)
        {
            _context = context;
        }

        // GET: api/Details/by-invoice?invoiceNumber=F001
        [HttpGet("by-invoice")]
        public IActionResult ByInvoiceNumber([FromQuery] string? invoiceNumber)
        {
            try
            {
                var query = _context.Details
                    .Include(d => d.Invoice)
                        .ThenInclude(i => i!.Customer)
                    .Where(d => d.Invoice!.Customer!.IsActive);

                if (!string.IsNullOrEmpty(invoiceNumber))
                    query = query.Where(d =>
                        d.Invoice!.InvoiceNumber.Contains(invoiceNumber));

                var result = query
                    .OrderBy(d => d.Invoice!.Customer!.FirstName)
                    .ThenBy(d => d.Invoice!.InvoiceNumber)
                    .Select(d => new
                    {
                        d.idDetails,
                        d.Amount,
                        d.Price,
                        d.SubTotal,
                        Factura = new
                        {
                            d.Invoice!.idInvoices,
                            d.Invoice.InvoiceNumber,
                            d.Invoice.Date,
                            d.Invoice.Total
                        },
                        Cliente = new
                        {
                            d.Invoice.Customer!.FirstName,
                            d.Invoice.Customer.LastName
                        }
                    }).ToList();

                if (!result.Any())
                    return Ok(new { mensaje = "No se encontraron detalles para ese número de factura" });

                return Ok(result);
            }
            catch (Exception ex)
            {
                return Ok(new { mensaje = "Error al buscar detalles: " + ex.Message });
            }
        }

        // GET: api/Details/by-date?from=2024-01-01&to=2024-12-31
        [HttpGet("by-date")]
        public IActionResult ByDateRange(
            [FromQuery] DateTime? from,
            [FromQuery] DateTime? to)
        {
            try
            {
                var query = _context.Details
                    .Include(d => d.Invoice)
                    .Include(d => d.Product)
                    .AsQueryable();

                if (from.HasValue)
                    query = query.Where(d => d.Invoice!.Date >= from.Value);

                if (to.HasValue)
                    query = query.Where(d => d.Invoice!.Date <= to.Value);

                var result = query
                    .OrderBy(d => d.Invoice!.Date)
                    .ThenBy(d => d.Product!.Name)
                    .Select(d => new
                    {
                        d.idDetails,
                        d.Amount,
                        d.Price,
                        d.SubTotal,
                        Factura = new
                        {
                            d.Invoice!.InvoiceNumber,
                            d.Invoice.Date,
                            d.Invoice.Total
                        },
                        Producto = new
                        {
                            d.Product!.idProducts,
                            d.Product.Name,
                            d.Product.Price
                        }
                    }).ToList();

                if (!result.Any())
                    return Ok(new { mensaje = "No se encontraron detalles en ese rango de fechas" });

                return Ok(result);
            }
            catch (Exception ex)
            {
                return Ok(new { mensaje = "Error al buscar detalles por fecha: " + ex.Message });
            }
        }
    }
}