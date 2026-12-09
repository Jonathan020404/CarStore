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
            //mappning
        };
    }
}
