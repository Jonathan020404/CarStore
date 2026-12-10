using System.Linq;
using Client.DTOs;
using Core.Entities;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Client.Extensions;

public static class CustomerMapping
{
    public static CustomersListDTO MapTo(this Customer customer)
    {
        return new CustomersListDTO()
        {
            Id = customer.Id,
            FirstName = customer.FirstName,
            LastName = customer.LastName,
            Email = customer.Email,
            Phone = customer.Phone,
            Address = customer.Address.AddressLine,
            PostalCode = customer.Address.PostalCode.Code,
            City = customer.Address.PostalCode.City.CityName,
            Transactions = customer.Transactions,
        };
    }
}
