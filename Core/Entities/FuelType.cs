using System.Runtime.InteropServices;

namespace Core.Entities;

public class FuelType : BaseEntity
{
    public required string Name { get; set; }
    public List<Car> Cars { get; set; } = [];
}
