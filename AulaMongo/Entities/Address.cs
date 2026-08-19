using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AulaMongo.Entities
{
    public class Address
    {
        //[BsonId]
        //[BsonRepresentation(BsonType.ObjectId)]
        //public string Id { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string Street { get; set; } = string.Empty;
        public int PostalCode { get; set; }
        public int Number { get; set; }
        public string Complement { get; set; } = string.Empty;

        public Address(string city, string state, string street, int postalCode, int number, string complement)
        {
            City = city;
            State = state;
            Street = street;
            PostalCode = postalCode;
            Number = number;
            Complement = complement;
        }
    }
}
