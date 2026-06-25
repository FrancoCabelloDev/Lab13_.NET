using Lab13API.Data;
using Lab13API.Models;
using Lab13API.Request;
using Microsoft.AspNetCore.Mvc;

namespace Lab13API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly Lab13Context _context;

        public ProductsController(Lab13Context context)
        {
            _context = context;
        }

        // GET: api/Products
        [HttpGet]
        public IActionResult GetAll()
        {
            var products = _context.Products
                .Where(p => p.IsActive)
                .Select(p => new
                {
                    p.idProducts,
                    p.Name,
                    p.Price
                }).ToList();

            return Ok(products);
        }

        // GET: api/Products/5
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var product = _context.Products
                .FirstOrDefault(p => p.idProducts == id && p.IsActive);

            if (product == null)
                return Ok(new { mensaje = "Producto no encontrado" });

            return Ok(new
            {
                product.idProducts,
                product.Name,
                product.Price
            });
        }

        // POST: api/Products
        [HttpPost]
        public IActionResult Create([FromBody] ProductRequest request)
        {
            try
            {
                var product = new Product
                {
                    Name = request.Name,
                    Price = request.Price,
                    IsActive = true
                };

                _context.Products.Add(product);
                _context.SaveChanges();

                return Ok(new { mensaje = "Producto registrado correctamente" });
            }
            catch (Exception ex)
            {
                return Ok(new { mensaje = "Error al registrar producto: " + ex.Message });
            }
        }

        // PUT: api/Products/5
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] ProductRequest request)
        {
            try
            {
                var product = _context.Products
                    .FirstOrDefault(p => p.idProducts == id && p.IsActive);

                if (product == null)
                    return Ok(new { mensaje = "Producto no encontrado" });

                product.Name = request.Name;
                product.Price = request.Price;

                _context.SaveChanges();

                return Ok(new { mensaje = "Producto actualizado correctamente" });
            }
            catch (Exception ex)
            {
                return Ok(new { mensaje = "Error al actualizar producto: " + ex.Message });
            }
        }

        // DELETE lógico: api/Products/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            try
            {
                var product = _context.Products
                    .FirstOrDefault(p => p.idProducts == id && p.IsActive);

                if (product == null)
                    return Ok(new { mensaje = "Producto no encontrado" });

                product.IsActive = false;
                _context.SaveChanges();

                return Ok(new { mensaje = "Producto eliminado correctamente" });
            }
            catch (Exception ex)
            {
                return Ok(new { mensaje = "Error al eliminar producto: " + ex.Message });
            }
        }
    }
}