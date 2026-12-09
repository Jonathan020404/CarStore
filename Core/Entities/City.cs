using System.Diagnostics.Contracts;
using Core.Entities;

namespace Core.Entities;

public class City : BaseEntity
{
    public required string CityName {get; set;}
}