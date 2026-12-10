using Core.Entities;

namespace Core.Specification;

public class CarSpecification : BaseSpecification<Car>
{
    public CarSpecification(string? searchValue, string? sort)
        : base(x =>
            string.IsNullOrWhiteSpace(searchValue)
            || x.RegNumber.ToLower().Contains(searchValue.ToLower())
        )
    {
        switch (sort)
        {
            default:
                AddOrderByAscending(x => x.Model.Manufacturer.ManufacturerName);
                break;
        }
        AddInclude(x => x.CarType!);
        AddInclude(x => x.FuelType!);
        //AddInclude("Transaction.Customer");
        AddInclude("Model.Manufacturer");
    }
}
