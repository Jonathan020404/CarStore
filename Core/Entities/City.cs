using System.Diagnostics.Contracts;

namespace Core.Entities;

public class City : BaseEntity
{
    public required string CityName { get; set; }
}