using CommunityToolkit.Mvvm.ComponentModel;

namespace CarStore.ViewModels;

public abstract class ViewModelBase : ObservableObject
{
    [ObservableProperty]
    public partial string PageTitle { get; set; } = "";
}
