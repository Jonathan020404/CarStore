using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Client.DTOs;
using Client.Extensions;
using CommunityToolkit.Mvvm.ComponentModel;
using Core.Entities;
using Core.Interfaces;
using Core.Specification;

namespace Client.ViewModels;

public partial class CarInformationViewModel : ViewModelBase
{
    private readonly IGenericRepository<Customer>? _repo;
    private readonly IMapper? _mapper;

    private int _customerId;

    [ObservableProperty]
    public partial ObservableCollection<CustomersListDTO> Customers { get; set; } = [];

    [ObservableProperty]
    public partial string SearchValue { get; set; } = string.Empty;

    public CarInformationViewModel()
    {
        PageTitle = "Bilinfo";
    }

    public CarInformationViewModel(IGenericRepository<Customer> repo, IMapper mapper)
    {
        PageTitle = "Bilinfo";
        _mapper = mapper;
        _repo = repo;
        //Init();
    }

    public async void Init(int id)
    {
        _customerId = id;
        await LoadCars();
    }

    public async Task LoadCars()
    {
        try
        {
            if (_repo is not null)
            {
                Console.WriteLine("Här kommer idet!");
                Console.WriteLine(_customerId);

                var customer = await _repo.FindByIdAsync(_customerId);

                SearchValue = _customerId.ToString();

                var entities = await _repo.ListAsync(new CustomerSpecification(SearchValue, null));

                //var cars = CarMapping.MapTo(entities);

                Customers = new ObservableCollection<CustomersListDTO>(
                    entities.Select(c => c.MapTo()).ToList()
                );

                foreach (var c in Customers)
                {
                    Console.WriteLine(c.Transactions![0].Car.RegNumber);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}
