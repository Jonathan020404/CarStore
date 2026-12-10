using System;
using Client.Enums;
using Client.Factories;
using Client.ViewModels;
using Core.Interfaces;
using Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Client.Helpers;

public static class ServiceCollectionExtensions
{
    public static void AddServices(this IServiceCollection collection)
    {
        collection.AddSingleton<MainWindowViewModel>();
        collection.AddSingleton<PageViewFactory>();
        collection.AddTransient<HomeViewModel>();
        collection.AddTransient<CarsViewModel>();
        collection.AddTransient<CustomersViewModel>();
        collection.AddTransient<AddCarViewModel>();
        collection.AddTransient<AddCustomerViewModel>();
        collection.AddTransient<CarInformationViewModel>();
        collection.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

        collection.AddSingleton<Func<PageViewsEnum, ViewModelBase>>(c =>
            name =>
                name switch
                {
                    PageViewsEnum.Home => c.GetRequiredService<HomeViewModel>(),
                    PageViewsEnum.Cars => c.GetRequiredService<CarsViewModel>(),
                    PageViewsEnum.AddCar => c.GetRequiredService<AddCarViewModel>(),
                    PageViewsEnum.AddCustomer => c.GetRequiredService<AddCustomerViewModel>(),
                    PageViewsEnum.Customers => c.GetRequiredService<CustomersViewModel>(),
                    PageViewsEnum.CarInformation => c.GetRequiredService<CarInformationViewModel>(),
                    _ => throw new InvalidOperationException(),
                }
        );
    }
}
