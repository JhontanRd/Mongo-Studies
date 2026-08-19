namespace AulaMongo.DTO
{
    public record CreateAddressReq(string City, string State, string Street, int PostalCode, int Number, string Complement);
}
