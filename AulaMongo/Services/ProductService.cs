using AulaMongo.DTO;
using AulaMongo.Entities;
using AulaMongo.Repositories;
using MongoDB.Bson;

namespace AulaMongo.Services
{
    public class ProductService
    {
        private readonly ProductRepository _productRepository;

        public ProductService(ProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task CreateProductAsync(ProductReq product)
        {
            // Implementation for creating a product

            Product p = new Product
            {
                Id = ObjectId.GenerateNewId().ToString(),
                Name = product.Name,
                Price = product.Price
            };

            // Here you would typically save the product to a database
            await _productRepository.CreateProductAsync(p);
        }

        public async Task<IEnumerable<Product>> GetProductsAsync()
        {
            return await _productRepository.GetProductsAsync();
        }
    }
}
