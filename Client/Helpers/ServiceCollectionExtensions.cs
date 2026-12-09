using System;
using Client.Enums;
using Client.Factories;
using Client.Services;
using Client.ViewModels;
using Core.Entities;
using Core.Interfaces;
using Core.InterFaces;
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
        collection.AddSingleton<IGenericRepository<Customer>, MockCustomerRepository>();
        collection.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

        collection.AddSingleton<Func<PageViewsEnum, ViewModelBase>>(c =>
            name =>
                name switch
                {
                    PageViewsEnum.Home => c.GetRequiredService<HomeViewModel>(),
                    PageViewsEnum.Cars => c.GetRequiredService<CarsViewModel>(),
                    PageViewsEnum.Customers => c.GetRequiredService<CustomersViewModel>(),
                    _ => throw new InvalidOperationException(),
                }
        );
    }
}
