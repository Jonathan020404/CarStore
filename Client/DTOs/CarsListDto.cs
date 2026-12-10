using System.Collections.Generic;
using Core.Entities;

namespace Client.DTOs;

public class CarsListDto
{
    public int Id { get; set; }
    public int Year { get; set; }
    public string? Color { get; set; }
    public double SalesPrice { get; set; }
    public int Mileage { get; set; }
    public string? RegNumber { get; set; }
    public string? Model { get; set; }
    public string? FuelType { get; set; }
    public string? CarType { get; set; }
    public string? Manufacturer { get; set; }
}
