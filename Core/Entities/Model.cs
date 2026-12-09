namespace Core.Entities;

public class Model : BaseEntity
{
    public required string ModelName { get; set; }
    public required Manufacturer Manufacturer { get; set; }
}
