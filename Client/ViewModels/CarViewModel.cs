using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Client.DTOs;
using CommunityToolkit.Mvvm.ComponentModel;
using Core.Entities;
using Core.Interfaces;
using Core.Specifications;

namespace Client.ViewModels;

public partial class CarsViewModel : ViewModelBase
{
    private readonly IGenericRepository<Car>? _repo;
    private readonly IMapper? _mapper;

    [ObservableProperty]
    public partial ObservableCollection<CarsListDto> Cars { get; set; } = [];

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

    private async Task LoadCars()
    {
        try
        {
            if (_repo is not null)
            {
                var entities = await _repo.ListAsync(new CarSpecification());

                var cars = _mapper!.Map<List<CarsListDto>>(entities);

                Cars = new ObservableCollection<CarsListDto>(cars);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}
