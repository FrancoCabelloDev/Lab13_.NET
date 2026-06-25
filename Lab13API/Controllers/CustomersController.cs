using Lab13API.Data;
using Lab13API.Models;
using Lab13API.Request;
using Microsoft.AspNetCore.Mvc;

namespace Lab13API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController : ControllerBase
    {
        private readonly Lab13Context _context;

        public CustomersController(Lab13Context context)
        {
            _context = context;
        }

        // GET: api/Customers
        [HttpGet]
        public IActionResult GetAll()
        {
            var customers = _context.Customers
                .Where(c => c.IsActive)
                .Select(c => new
                {
                    c.idCustomers,
                    c.FirstName,
                    c.LastName,
                    c.DocumentNumber
                }).ToList();

            return Ok(customers);
        }

        // GET: api/Customers/5
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var customer = _context.Customers
                .FirstOrDefault(c => c.idCustomers == id && c.IsActive);

            if (customer == null)
                return Ok(new { mensaje = "Cliente no encontrado" });

            return Ok(new
            {
                customer.idCustomers,
                customer.FirstName,
                customer.LastName,
                customer.DocumentNumber
            });
        }

        // POST: api/Customers
        [HttpPost]
        public IActionResult Create([FromBody] CustomerRequest request)
        {
            try
            {
                var customer = new Customer
                {
                    FirstName = request.FirstName,
                    LastName = request.LastName,
                    DocumentNumber = request.DocumentNumber,
                    IsActive = true
                };

                _context.Customers.Add(customer);
                _context.SaveChanges();

                return Ok(new { mensaje = "Cliente registrado correctamente" });
            }
            catch (Exception ex)
            {
                return Ok(new { mensaje = "Error al registrar cliente: " + ex.Message });
            }
        }

        // PUT: api/Customers/5
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] CustomerRequest request)
        {
            try
            {
                var customer = _context.Customers
                    .FirstOrDefault(c => c.idCustomers == id && c.IsActive);

                if (customer == null)
                    return Ok(new { mensaje = "Cliente no encontrado" });

                customer.FirstName = request.FirstName;
                customer.LastName = request.LastName;
                customer.DocumentNumber = request.DocumentNumber;

                _context.SaveChanges();

                return Ok(new { mensaje = "Cliente actualizado correctamente" });
            }
            catch (Exception ex)
            {
                return Ok(new { mensaje = "Error al actualizar cliente: " + ex.Message });
            }
        }

        // DELETE lógico: api/Customers/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            try
            {
                var customer = _context.Customers
                    .FirstOrDefault(c => c.idCustomers == id && c.IsActive);

                if (customer == null)
                    return Ok(new { mensaje = "Cliente no encontrado" });

                customer.IsActive = false;
                _context.SaveChanges();

                return Ok(new { mensaje = "Cliente eliminado correctamente" });
            }
            catch (Exception ex)
            {
                return Ok(new { mensaje = "Error al eliminar cliente: " + ex.Message });
            }
        }

        // GET: api/Customers/search?firstName=&lastName=&documentNumber=
        [HttpGet("search")]
        public IActionResult Search(
            [FromQuery] string? firstName,
            [FromQuery] string? lastName,
            [FromQuery] string? documentNumber)
        {
            try
            {
                var query = _context.Customers
                    .Where(c => c.IsActive);

                if (!string.IsNullOrEmpty(firstName))
                    query = query.Where(c => c.FirstName.Contains(firstName));

                if (!string.IsNullOrEmpty(lastName))
                    query = query.Where(c => c.LastName.Contains(lastName));

                if (!string.IsNullOrEmpty(documentNumber))
                    query = query.Where(c => c.DocumentNumber.Contains(documentNumber));

                var result = query
                    .OrderByDescending(c => c.LastName)
                    .Select(c => new
                    {
                        c.idCustomers,
                        c.FirstName,
                        c.LastName,
                        c.DocumentNumber
                    }).ToList();

                if (!result.Any())
                    return Ok(new { mensaje = "No se encontraron clientes con esos criterios" });

                return Ok(result);
            }
            catch (Exception ex)
            {
                return Ok(new { mensaje = "Error al buscar clientes: " + ex.Message });
            }
        }
    }
}