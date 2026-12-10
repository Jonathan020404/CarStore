using System;
using System.Reflection;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Client.Helpers;
using Client.ViewModels;
using Client.Views;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Client;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        var collection = new ServiceCollection();
        collection.AddServices();

        collection.AddLogging();
        collection.AddAutoMapper(config =>
        {
            config.LicenseKey =
                "eyJhbGciOiJSUzI1NiIsImtpZCI6Ikx1Y2t5UGVubnlTb2Z0d2FyZUxpY2Vuc2VLZXkvYmJiMTNhY2I1OTkwNGQ4OWI0Y2IxYzg1ZjA4OGNjZjkiLCJ0eXAiOiJKV1QifQ.eyJpc3MiOiJodHRwczovL2x1Y2t5cGVubnlzb2Z0d2FyZS5jb20iLCJhdWQiOiJMdWNreVBlbm55U29mdHdhcmUiLCJleHAiOiIxODMwMzg0MDAwIiwiaWF0IjoiMTc5NjI4NTI5OCIsImFjY291bnRfaWQiOiIwMWEyM2FmMTcxZDM3ZTQ3YmEyMzk4YzUxZWYzY2FiOSIsImN1c3RvbWVyX2lkIjoiMDFhMjNhZjE3MWQzN2U0N2JhMjM5OGM1MWVmM2NhYjkiLCJzdWJfaWQiOiItIiwiZWRpdGlvbiI6IjAiLCJ0eXBlIjoiMiIsInRlcm1fZW5kIjoiMTgyNzc5MjAwMCJ9.dDyXEdGXcPQ9r8XaV6XvllGPQYnergk55flpmEqncQiXX1KWVda-XbgaV8-Dj1N1u6wluGS5eACuLCothDXx2hMCQjhRkqKVwBvrPkMNK1CKJMce8vRJApjpCks_25TwFYXDDNK1q-UHEvokjSV9e3rzL0WxMpEwEa4ZeffOXzaFaYJNw0RHBxL6NdsjLobF0uPiWrCABFTphYB9xZi-DKlWPWQo8r5mvE1tmrJrC_pTGa5Lg5mpoeDCUOtH6X4Spn3Kwenq0EFkLq8iU1Z948E_rwd8vIjHmG13cE1q-s33gw1URWeitL5ieN71tbt40mqe0cYJxH8eMUyXnCAatg";
            //config.AddProfile<MappingProfiles>();
        });

        var builder = Host.CreateApplicationBuilder();
        builder.Configuration.AddUserSecrets(Assembly.GetExecutingAssembly());
        var connectionString = builder.Configuration.GetConnectionString("pgsql");

        collection.AddDbContext<CarStoreDbContext>(options =>
        {
            options.UseNpgsql(connectionString);
            options.LogTo(Console.WriteLine, LogLevel.Information);
        });

        var serviceProvider = collection.BuildServiceProvider();
        var vm = serviceProvider.GetRequiredService<MainWindowViewModel>();

        var context = serviceProvider.GetRequiredService<CarStoreDbContext>();

        try
        {
            context.Database.Migrate();
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow() { DataContext = vm };
        }

        base.OnFrameworkInitializationCompleted();
    }
}
