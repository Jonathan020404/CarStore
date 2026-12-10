using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using Client.DTOs;
using Client.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Core.Entities;
using Core.Interfaces;
using Core.Specification;

namespace Client.ViewModels;

public partial class AddCarViewModel : ViewModelBase
{
    private readonly IGenericRepository<Car>? _repo;
    private readonly IMapper? _mapper;

    [ObservableProperty]
    public partial int Id { get; set; }

    [ObservableProperty]
    public partial int Year { get; set; }

    [ObservableProperty]
    public partial string? Color { get; set; }

    [ObservableProperty]
    public partial double SalesPrice { get; set; }

    [ObservableProperty]
    public partial string? RegNumber { get; set; }

    [ObservableProperty]
    public partial string? Model { get; set; }

    [ObservableProperty]
    public partial string? Manufacturer { get; set; }

    public AddCarViewModel()
    {
        PageTitle = "Lägg till bil";
    }

    public AddCarViewModel(IGenericRepository<Car> repo, IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
        PageTitle = "Ny Produkt";
    }

    [RelayCommand]
    private async Task Save()
    {
        try
        {
            if (_repo is not null)
            {
                Car car = new()
                {
                    RegNumber = RegNumber!,
                    SalesPrice = SalesPrice,
                    Model = new()
                    {
                        ModelName = Model!,
                        Manufacturer = new() { ManufacturerName = Manufacturer! },
                    },
                    Year = Year,
                    Color = Color,
                    CarTypeId = 1,
                    FuelTypeId = 1,
                    Doors = 4,
                };

                _repo.Add(car);

                if (await _repo.SaveAllAsync())
                {
                    Console.WriteLine("Saved");
                }

                ClearData();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    private void ClearData()
    {
        //sätt fält till 0 eller string.empty
    }
}
