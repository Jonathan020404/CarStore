using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Client.DTOs;
using Client.Extensions;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Core.Entities;
using Core.Interfaces;
using Core.Specification;

namespace Client.ViewModels;

public partial class CarsViewModel : ViewModelBase
{
    private readonly IGenericRepository<Car>? _repo;
    private readonly IMapper? _mapper;

    [ObservableProperty]
    public partial ObservableCollection<CarsListDto> Cars { get; set; } = [];

    [ObservableProperty]
    public partial string SearchValue { get; set; } = string.Empty;

    public CarsViewModel()
    {
        PageTitle = "Bilar";
    }

    public CarsViewModel(IGenericRepository<Car> repo, IMapper mapper)
    {
        PageTitle = "Bilar";
        _mapper = mapper;
        _repo = repo;
        Init();
    }

    private async void Init()
    {
        await LoadCars();
    }

    [RelayCommand]
    private async Task Search()
    {
        await LoadCars();
    }

    public async Task LoadCars()
    {
        try
        {
            if (_repo is not null)
            {
                var entities = await _repo.ListAsync(new CarSpecification(SearchValue, null));

                //var cars = CarMapping.MapTo(entities);

                Cars = new ObservableCollection<CarsListDto>(
                    entities.Select(c => c.MapTo()).ToList()
                );
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}
