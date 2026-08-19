using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AulaMongo.Entities
{
    public class Client
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string CellPhone { get; set; } = string.Empty;
        public Address? Address { get; set; }

        public Client(string name, string email, string cellPhone, Address? address)
        {
            Name = name;
            Email = email;
            CellPhone = cellPhone;
            Address = address;
        }
    }
}
