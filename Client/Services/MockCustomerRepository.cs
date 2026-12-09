using System.IO;
using System.Text.Json;
using System.Collections.Generic;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using Core.Entities;
using Core.InterFaces;

namespace Client.Services;

public class MockCustomerRepository : IGenericRepository<Customer>

{
    private readonly List<Customer> _customers = [];

    public MockCustomerRepository()
    {
        var jsonOptions = new JsonSerializerOptions()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };
        var customerData = File.ReadAllText("../Infrastructure/Data/TestData/customers.json");
        var customers = JsonSerializer.Deserialize<List<Customer>>(customerData, jsonOptions);

        if (customers == null) return;

        for (int i = 0; i < customers.Count; i++)
        {
            customers[i].Id = i + 1;
        }

        _customers.AddRange(customers);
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
        return Task.FromResult<IReadOnlyList<Customer>>(_customers);
    }

    public Task<IReadOnlyList<Customer>> ListAsync(ISpecifications<Customer> spec)
    {
        return Task.FromResult<IReadOnlyList<Customer>>(_customers);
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