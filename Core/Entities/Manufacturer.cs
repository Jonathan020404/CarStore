namespace Core.Entities;

public class Manufacturer : BaseEntity
{
    public required string ManufacturerName { get; set; }
    public List<Model> Models { get; set; } = [];
}
