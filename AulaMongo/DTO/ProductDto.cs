namespace AulaMongo.DTO
{
    public record ProductReq(string Name, decimal Price);

    public record ProductRes(string Id, string Name, decimal Price);
}
