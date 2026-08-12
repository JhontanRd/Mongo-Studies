using AulaMongo.Entities;
using MongoDB.Driver;

namespace AulaMongo.Repositories
{
    public class ProductRepository
    {
        private readonly IMongoCollection<Product> _products;

        public ProductRepository(IMongoClient mongoClient)
        {
            var database = mongoClient.GetDatabase("ProductsDB");
            _products = database.GetCollection<Product>("Products");
        }

        public async Task CreateProductAsync(Product product)
        {
            await _products.InsertOneAsync(product);
        }
    }
}
