namespace Core.Entities;

public class Car : BaseEntity
{
    public int Year { get; set; }
    public required string Color { get; set; }
    public double SalesPrice { get; set; }
    public int Milage { get; set; }
    public required string RegNumber { get; set; }
    public int Doors { get; set; }
    public bool WinterTyres { get; set; }
    public int ModelId { get; set; }
    public int FuelTypeId { get; set; }
    public int CarTypeId { get; set; }
    public int TransactionId { get; set; }
    public required Model Model { get; set; }
    public FuelType? FuelType { get; set; }
    public CarType? CarType { get; set; }
    public List<Transaction> Transactions { get; set; } = [];
}
