using MongoDB.Bson.Serialization.Attributes;

namespace Coursary.Catalog.API.Repositories;

public class BaseEntity
{
    [BsonElement("_id")]
    public Guid Id { get; set; }
}