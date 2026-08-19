using AulaMongo.Entities;
using MongoDB.Driver;

namespace AulaMongo.Repositories
{
    public class ClientRepository
    {
        private readonly IMongoCollection<Client> _clients;

        public ClientRepository(IMongoClient mongoClient)
        {
            var database = mongoClient.GetDatabase("aula_mongo");
            _clients = database.GetCollection<Client>("clients");
        }

        public async Task<Client> InsertClientAsync(Client newClient)
        {
            await _clients.InsertOneAsync(newClient);
            return newClient;
        }
    }
}
