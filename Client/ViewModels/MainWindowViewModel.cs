using Client.Factories;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Client.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly PageViewFactory? _pageViewFactory;

    [ObservableProperty]
    public partial ViewModelBase CurrentView { get; set; } = new();

    [ObservableProperty]
    public partial bool IsBusy { get; set; }

    public MainWindowViewModel() { }

    public MainWindowViewModel(PageViewFactory pageViewFactory)
    {
        _pageViewFactory = pageViewFactory;
        GoToHome();
    }

    [RelayCommand]
    private void GoToHome() =>
        CurrentView = _pageViewFactory!.LoadPageViewModel(Enums.PageViewsEnum.Home);

    [RelayCommand]
    private void GoToCars() =>
        CurrentView = _pageViewFactory!.LoadPageViewModel(Enums.PageViewsEnum.Cars);

    [RelayCommand]
    private void GoToCustomers() =>
        CurrentView = _pageViewFactory!.LoadPageViewModel(Enums.PageViewsEnum.Customers);

    [RelayCommand]
    private void GoToAddCar() =>
        CurrentView = _pageViewFactory!.LoadPageViewModel(Enums.PageViewsEnum.AddCar);

    [RelayCommand]
    private void GoToAddCustomer() =>
        CurrentView = _pageViewFactory!.LoadPageViewModel(Enums.PageViewsEnum.AddCustomer);

    [RelayCommand]
    private void GoToCarInformation(int id)
    {
        CurrentView = _pageViewFactory!.LoadPageViewModel(Enums.PageViewsEnum.CarInformation);
        ((CarInformationViewModel)CurrentView).Init(id);
    }
}
