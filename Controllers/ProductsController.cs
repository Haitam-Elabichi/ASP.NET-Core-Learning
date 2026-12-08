using Microsoft.AspNetCore.Mvc;using HRsystem.Data;
using HRsystem.Models;

namespace HRsystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly ApplicationDbContext _dbcontext;

        public ProductsController(ApplicationDbContext dbcontext)
        {
            _dbcontext = dbcontext;
        }

        // GET: api/Products
        [HttpGet]
        public IActionResult GetProducts()
        {
            var products = _dbcontext.Products.ToList();
            return Ok(products);
        }

        // GET: api/Products/{id}
       // all fuction use name in [] i mean attribute
        [HttpGet("{id}")]
        public IActionResult GetProduct(int id)
        {
            var product = _dbcontext.Products.Find(id);
            if (product == null)
            {
                return NotFound();
            }
            return Ok(product);
        }

        // POST: api/Products
        [HttpPost]
        public async Task<ActionResult<int>> CreateProduct(Product product)
        {
            product.Id = 0;

            _dbcontext.Products.Add(product);
            await _dbcontext.SaveChangesAsync();
            return Ok(product.Id);

        }

        // PUT: api/Products/{id}
        [HttpPut("{id}")]
        public IActionResult UpdateProduct(int id, Product updatedProduct)
        {
            var product = _dbcontext.Products.Find(id);
            if (product == null)
            {
                return NotFound();
            }

            product.Name = updatedProduct.Name;
            product.Price = updatedProduct.Price;
            _dbcontext.SaveChanges();

            return NoContent();
        }

        // DELETE: api/Products/{id}
        [HttpDelete("{id}")]
        public IActionResult DeleteProduct(int id)
        {
            var product = _dbcontext.Products.Find(id);
            if (product == null)
            {
                return NotFound();
            }

            _dbcontext.Products.Remove(product);
            _dbcontext.SaveChanges();

            return NoContent();
        }
    }
}
