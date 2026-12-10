using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Client.DTOs;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Core.Entities;
using Core.Interfaces;

namespace Client.ViewModels;

public partial class AddCustomerViewModel : ViewModelBase
{
    private readonly IGenericRepository<Customer>? _repo;

    [ObservableProperty]
    public partial string FirstName { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string LastName { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Email { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Phone { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string AddressLine { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string PostalCode { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string City { get; set; } = string.Empty;

    [ObservableProperty]
    public partial ObservableCollection<CustomersListDTO> Customers { get; set; } = [];

    public AddCustomerViewModel()
    {
        PageTitle = "Lägg till en ny kund";
    }

    public AddCustomerViewModel(IGenericRepository<Customer> repo)
    {
        _repo = repo;
        PageTitle = "Ny Kund";
    }

    [RelayCommand]
    private async Task Save()
    {
        // Behöver eventuellt göra validering här...
        Customer customer = new()
        {
            FirstName = FirstName,
            LastName = LastName,
            Email = Email,
            Phone = Phone,
            Address = new()
            {
                AddressLine = AddressLine,
                PostalCode = new()
                {
                    Code = PostalCode,
                    City = new() { CityName = City },
                },
            },
        };

        /*await*/
        _repo!.Add(customer);

        if (await _repo.SaveAllAsync())
        {
            Console.WriteLine("Saved");
        }

        ClearData();
    }

    private void ClearData()
    {
        FirstName = string.Empty;
        LastName = string.Empty;
        Email = string.Empty;
        Phone = string.Empty;
        AddressLine = string.Empty;
        PostalCode = string.Empty;
        City = string.Empty;
    }
}
