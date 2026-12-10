using System.Runtime.InteropServices;

namespace Core.Entities;

public class Customer : BaseEntity
{
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string Email { get; set; }
    public string? Phone { get; set; }
    public int AddressId { get; set; }
    public required Address Address { get; set; }
    public List<Transaction> Transactions { get; set; } = [];

}