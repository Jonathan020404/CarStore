
using Core.Entities;

namespace Core.Specification;

public class CustomerSpecification : BaseSpecification<Customer>
{
    public CustomerSpecification(string? searchValue, string? sort) : base(x =>
        string.IsNullOrWhiteSpace(searchValue) || x.Email.ToLower().Contains(searchValue.ToLower())
    )
    {
        switch (sort)
        {
            case "lastNameAsc":
                AddOrderByAscending(x => x.LastName);
                break;
            case "lastNameDesc":
                AddOrderByDescending(x => x.LastName);
                break;
            default:
                AddOrderByAscending(x => x.Id);
                break;
        }

        AddInclude("Addresses.PostalCode.City");
    }
}
