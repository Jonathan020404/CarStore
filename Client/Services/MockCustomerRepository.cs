using System.Collections.Generic;
using System.Threading.Tasks;
using Core.Entities;
using Core.InterFaces;

namespace Client.Services;

public class MockCustomerRepository : IGenericRepository<Customer>

{
    private readonly List<Customer> _customers = [];

    public MockCustomerRepository()
    {
        var goteborg = new City { Id = 1, CityName = "Göteborg" };
        var postal
    }
    
    public void Add(Customer Enteties)
    {
        throw new System.NotImplementedException();
    }

    public void Delete(Customer Enteties)
    {
        throw new System.NotImplementedException();
    }

    public Task<IReadOnlyList<Customer>> ListAllAsync()
    {
        throw new System.NotImplementedException();
    }

    public Task<IReadOnlyList<Customer>> ListAsync(ISpecifications<Customer> spec)
    {
        throw new System.NotImplementedException();
    }

    public Task<Customer?> FindIdByAsync(int Id)
    {
        throw new System.NotImplementedException();
    }

    public void Update(Customer Enteties)
    {
        throw new System.NotImplementedException();
    }

    public Task<bool> SaveAllAsync()
    {
        throw new System.NotImplementedException();
    }
}