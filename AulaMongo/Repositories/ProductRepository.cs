using AulaMongo.Entities;
using MongoDB.Driver;

namespace AulaMongo.Repositories
{
    public class ProductRepository
    {
        private readonly IMongoCollection<Product> _products;

        public ProductRepository(IMongoClient mongoClient)
        {
            var database = mongoClient.GetDatabase("aula_mongo");
            _products = database.GetCollection<Product>("products");
        }

        public async Task CreateProductAsync(Product product)
        {
            await _products.InsertOneAsync(product);
        }

        public async Task CreateManyProductsAsync(IEnumerable<Product> products)
        {
            await _products.InsertManyAsync(products);
        }

        public async Task<IEnumerable<Product>> GetProductsAsync()
        {
            return await _products.Find(_ => true).ToListAsync();
        }

        public async Task<Product> GetProductByIdAsync(string id)
        {
            return await _products.Find(p => p.Id == id).FirstOrDefaultAsync();
        }

        public async Task UpdateProductAsync(string id, Product updatedProduct)
        {
            await _products
                .UpdateOneAsync(p => p.Id == id, Builders<Product>.Update
                .Set(p => p.Name, updatedProduct.Name)
                .Set(p => p.Price, updatedProduct.Price));
        }

        public async Task DeleteProductAsync(string id)
        {
            await _products.DeleteOneAsync(p => p.Id == id);
        }
    }
}
