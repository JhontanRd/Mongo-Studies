
using AulaMongo.DTO;
using AulaMongo.Services;
using Microsoft.AspNetCore.Mvc;
using Minio;
using Minio.DataModel.Args;

namespace AulaMongo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly ProductService _productService;
        private readonly IMinioClient _minioClient;

        public ProductsController(ProductService productService, IMinioClient minioClient)
        {
            _productService = productService;
            _minioClient = minioClient;
        }

        [HttpPost]
        public async Task<IActionResult> CreateProduct([FromBody] ProductReq product)
        {
            await _productService.CreateProductAsync(product);
            return Created("Product created successfully", product);
        }

        [HttpPost("batch")]
        public async Task<IActionResult> CreateManyProducts([FromBody] IEnumerable<ProductReq> products)
        {
            await _productService.CreateManyProductsAsync(products);
            return Created("Products created successfully", products);
        }

        [HttpGet]
        public async Task<IActionResult> GetProducts()
        {
            var products = await _productService.GetProductsAsync();
            return Ok(products);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProductById([FromRoute] string id)
        {
            var product = await _productService.GetProductByIdAsync(id);
            return Ok(product);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct([FromRoute] string id, [FromBody] ProductReq updatedProduct)
        {
            await _productService.UpdateProductAsync(id, updatedProduct);
            return Ok(updatedProduct);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct([FromRoute] string id)
        {
            await _productService.DeleteProductAsync(id);
            return NoContent();
        }

        // Method to upload a file to MinIO
        [HttpPost("upload")]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            using var stream = file.OpenReadStream();

            var args = new PutObjectArgs()
                .WithBucket("products")
                .WithObject(file.FileName)
                .WithStreamData(stream)
                .WithObjectSize(file.Length)
                .WithContentType(file.ContentType);

            await _minioClient.PutObjectAsync(args);

            return Ok();
        }
    }
}
