using System.Diagnostics.Contracts;

namespace Core.Enteties;

public class City : BaseEntity
{
    public required string CityName {get; set;}
}