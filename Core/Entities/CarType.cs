namespace Core.Entities;

public class CarType : BaseEntity
{
    public required string Name { get; set; }
    public List<Car> Cars { get; set; } = [];
}
