using Core.Enteties;

namespace Core.Enteties;

public class Address : BaseEntity
{
    public required string AddressLine {get; set;}
    public required PostalCode PostalCode {get; set;}

}