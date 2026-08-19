using AulaMongo.DTO;
using AulaMongo.Services;
using Microsoft.AspNetCore.Mvc;
using Minio;

namespace AulaMongo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClientsController : ControllerBase
    {
        private readonly ClientService _clientService;
        private readonly IMinioClient _minioClient;

        public ClientsController(ClientService clientService, IMinioClient minioClient)
        {
            _clientService = clientService;
            _minioClient = minioClient;
        }

        [HttpPost]
        public async Task<IActionResult> CreateClientAsync([FromBody] CreateClientReq request)
        {
            var client = await _clientService.CreateClientAsync(request);
            return Created("Client created successfully", client);
        }
    }
}
