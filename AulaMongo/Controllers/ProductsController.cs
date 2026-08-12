
using AulaMongo.DTO;
using AulaMongo.Services;
using Microsoft.AspNetCore.Mvc;

namespace AulaMongo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly ProductService _productService;

        public ProductsController(ProductService productService)
        {
            _productService = productService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateProduct([FromBody] ProductReq product)
        {
            await _productService.CreateProductAsync(product);

            return Ok("Product created successfully");
        }
    }
}
