using DockerBasicAssignment.Models;
using DockerBasicAssignment.Services;
using Microsoft.AspNetCore.Mvc;

namespace DockerBasicAssignment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {

        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        // GET: api/products
        [HttpGet]
        public IActionResult Get()
        {
            var products = _productService.GetProducts();

            return Ok(products);
        }

        // GET: api/products/1
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var product = _productService.GetProductById(id);

            if (product == null)
            {
                return NotFound($"Product with Id {id} not found.");
            }

            return Ok(product);
        }

        // POST: api/products
        [HttpPost]
        public IActionResult Post([FromBody] Product product)
        {
            _productService.AddProduct(product);

            return Ok($"Product '{product.ProductName}' added successfully.");
        }

        // PUT: api/products/1
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] Product product)
        {
            var updated = _productService.UpdateProduct(id, product);

            if (!updated)
            {
                return NotFound($"Product with Id {id} not found.");
            }

            return Ok($"Product with Id {id} updated successfully.");
        }

        // DELETE: api/products/1
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var deleted = _productService.DeleteProduct(id);

            if (!deleted)
            {
                return NotFound($"Product with Id {id} not found.");
            }

            return Ok($"Product with Id {id} deleted successfully.");
        }
    }
}
