using System;
using System.Threading.Tasks;
using Client.Interfaces;
using Client.Models;
using Client.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Core.Entities;
using Core.Interfaces;

namespace Client.ViewModels;

public partial class AddCarViewModel : ViewModelBase
{
    private readonly IGenericRepository<Car>? _repo;
    private readonly IMapper? _mapper;

    //[ObservableProperty]
    //props här!!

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
        // Behöver eventuellt göra validering här...
        Car car = new()
        {
            //mappning här
        };

        await _repo.Add(car);

        ClearData();
    }

    private void ClearData()
    {
        //sätt fält till 0 eller string.empty
    }
}
