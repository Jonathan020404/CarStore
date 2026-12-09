using Core.Entities;
using Client.DTOs;

namespace Client.Extensions;

public static class CustomerMapping
{
    public static CustomersListDTO MapTo(this Customer customer)
    {
        return new CustomersListDTO
        {
            Id = customer.Id,
            FirstName = customer.FirstName,
            LastName = customer.LastName,
            Email = customer.Email,
            Phone = customer.Phone.ToString(),
            Address = customer.Address.AddressLine,
            PostalCode = customer.Address.PostalCode.Code,
            City = customer.Address.PostalCode.City.CityName,
        };
    }
}