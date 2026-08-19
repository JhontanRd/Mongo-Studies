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

        public async Task CreateManyProductsAsync(IEnumerable<ProductReq> products)
        {
            var productEntities = products.Select(p => new Product
            {
                Id = ObjectId.GenerateNewId().ToString(),
                Name = p.Name,
                Price = p.Price
            });
            await _productRepository.CreateManyProductsAsync(productEntities);
        }

        public async Task<IEnumerable<Product>> GetProductsAsync()
        {
            return await _productRepository.GetProductsAsync();
        }

        public async Task<Product> GetProductByIdAsync(string id)
        {
            return await _productRepository.GetProductByIdAsync(id);
        }

        public async Task UpdateProductAsync(string id, ProductReq updatedProduct)
        {
            Product p = new Product
            {
                Id = id,
                Name = updatedProduct.Name,
                Price = updatedProduct.Price
            };
            await _productRepository.UpdateProductAsync(id, p);
        }

        public async Task DeleteProductAsync(string id)
        {
            await _productRepository.DeleteProductAsync(id);
        }
    }
}
