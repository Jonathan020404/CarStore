using System.Collections.Generic;
using Core.Entities;

namespace Client.DTOs;

public class CarsListDto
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
    public required string Model { get; set; }
    public required string FuelType { get; set; }
    public required string CarType { get; set; }
    public required string Transaction { get; set; }
    public required string Manifacturer { get; set; }
}
