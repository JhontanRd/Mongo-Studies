using AulaMongo.Entities;

namespace AulaMongo.DTO
{
    public record CreateClientReq(string Name, string Email, string CellPhone, CreateAddressReq? Address);
}
