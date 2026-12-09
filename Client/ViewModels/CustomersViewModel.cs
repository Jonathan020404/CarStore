using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Client.DTOs;
using CommunityToolkit.Mvvm.ComponentModel;
using Core.Entities;
using Core.InterFaces;

namespace Client.ViewModels;

public partial class CustomersViewModel : ViewModelBase
{
    private readonly IGenericRepository<Customer>? _repo;

    [ObservableProperty]
    public partial ObservableCollection<CustomersListDTO> Customers { get; set; } = [];

    public CustomersViewModel()
    {
        PageTitle = "Kunder";
    }

    public CustomersViewModel(IGenericRepository<Customer> repo)
    {
        PageTitle = "Kunder";
        _repo = repo;
        Init();
    }

    private async void Init()
    {
        await LoadCustomers();
    }

    private async Task LoadCustomers()
    {
        try
        {
            if (_repo is not null)
            {
                var entities = await _repo.ListAllAsync();

                // TODO: mappning i nästa steg...
                // Customers = new ObservableCollection<CustomersListDTO>(Customers);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}