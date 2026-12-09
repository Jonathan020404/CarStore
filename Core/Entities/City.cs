
namespace Core.Entities;

public class City : BaseEntity
{
    public required string CityName { get; set; }
    public List<PostalCode> PostalCodes { get; set; } = [];
}