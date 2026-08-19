using AulaMongo.DTO;
using AulaMongo.Entities;
using AulaMongo.Repositories;

namespace AulaMongo.Services
{
    public class ClientService
    {
        private readonly ClientRepository ClientRepository;

        public ClientService(ClientRepository clientRepository)
        {
            ClientRepository = clientRepository;
        }


        public async Task<Client> CreateClientAsync(CreateClientReq request)
        {
            Client newClient = new Client(request.Name, request.Email, request.CellPhone,
                new Address(request.Address.City, request.Address.State, request.Address.Street, request.Address.PostalCode, request.Address.Number, request.Address.Complement));

            var toInsert = await ClientRepository.InsertClientAsync(newClient);

            return toInsert;
        }
    }
}
