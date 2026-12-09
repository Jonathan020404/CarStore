using Core.Entities;

namespace Core.Entities;

public class Address : BaseEntity
{
    public required string AddressLine {get; set;}
    public required PostalCode PostalCode {get; set;}

}