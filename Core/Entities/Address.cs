
namespace Core.Entities;

public class Address : BaseEntity
{
    public required string AddressLine { get; set; }
    public int PostalCodeId { get; set; }
    public required PostalCode PostalCode { get; set; }
    public List<Customer> Customers { get; set; } = [];

}