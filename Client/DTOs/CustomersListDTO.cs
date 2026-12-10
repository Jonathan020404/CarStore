using System.Collections.Generic;
using Core.Entities;

namespace Client.DTOs;

public class CustomersListDTO
{
    public int Id { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string Email { get; set; }
    public string? Phone { get; set; }
    public required string Address { get; set; }
    public required string PostalCode { get; set; }
    public required string City { get; set; }
    public List<Transaction>? Transactions { get; set; }
}
