using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Client.DTOs;
using Client.Extensions;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Core.Entities;
using Core.Interfaces;
using Core.Specification;

namespace Client.ViewModels;

public partial class CustomersViewModel : ViewModelBase
{
    private readonly IGenericRepository<Customer>? _repo;

    [ObservableProperty]
    public partial ObservableCollection<CustomersListDTO> Customers { get; set; } = [];

    [ObservableProperty]
    public partial bool ShowDialog { get; set; }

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

    [RelayCommand]
    private void Ok()
    {
        ShowDialog = false;
    }

    [RelayCommand]
    private void ShowTransaction()
    {
        ShowDialog = true;
    }

    private async Task LoadCustomers()
    {
        try
        {
            if (_repo is not null)
            {
                var entities = await _repo.ListAsync(new CustomerSpecification(null, null));

                var customers = entities.Select(c => c.MapTo()).ToList();
                Customers = new ObservableCollection<CustomersListDTO>(customers);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}
