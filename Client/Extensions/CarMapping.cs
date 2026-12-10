using Client.DTOs;
using Core.Entities;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Client.Extensions;

public static class CarMapping
{
    public static CarsListDto MapTo(this Car car)
    {
        return new CarsListDto
        {
            Id = car.Id,
            Year = car.Year,
            Color = car.Color,
            SalesPrice = car.SalesPrice,
            Mileage = car.Mileage,
            RegNumber = car.RegNumber,
            Model = car.Model.ModelName,
            FuelType = car.FuelType!.Name,
            CarType = car.CarType!.Name,
            Manufacturer = car.Model.Manufacturer.ManufacturerName,
        };
    }
}
