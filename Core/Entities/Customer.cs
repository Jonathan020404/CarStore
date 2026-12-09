using Core.Entities;

namespace Core.Entities;

public class Customer: BaseEntity
{
    public required string FirstName {get; set;}
    public required string LastName {get; set;}
    public required string Emial {get; set;}
    public int Phone {get; set;}
    public required Address Address {get; set;}

}