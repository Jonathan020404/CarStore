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
            //config.LicenseKey = "insertlicensekeyhere";
            config.LicenseKey = "eyJhbGciOiJSUzI1NiIsImtpZCI6Ikx1Y2t5UGVubnlTb2Z0d2FyZUxpY2Vuc2VLZXkvYmJiMTNhY2I1OTkwNGQ4OWI0Y2IxYzg1ZjA4OGNjZjkiLCJ0eXAiOiJKV1QifQ.eyJpc3MiOiJodHRwczovL2x1Y2t5cGVubnlzb2Z0d2FyZS5jb20iLCJhdWQiOiJMdWNreVBlbm55U29mdHdhcmUiLCJleHAiOiIxODMwMzg0MDAwIiwiaWF0IjoiMTc5NjI4NTc2NCIsImFjY291bnRfaWQiOiIwMWEyM2FmMjA4YjQ3MDNlOGU2ZDQ2YjVhY2FhMjA0MSIsImN1c3RvbWVyX2lkIjoiMDFhMjNhZjIwOGI0NzAzZThlNmQ0NmI1YWNhYTIwNDEiLCJzdWJfaWQiOiItIiwiZWRpdGlvbiI6IjAiLCJ0eXBlIjoiMiIsInRlcm1fZW5kIjoiMTgyNzc5MjAwMCJ9.Qq3ymu1piF5wo9sM9s33ATRjAZjx6HXhH2ibg8BCWkP75_31Zz2SagHOh2Wy6zbXqU9-4G0C2DTM1FPpjh1LJUctgol2OSWXNMWRFDDiq8MBavUhoqCWN698DojxFXdSKfbFz757Ktzhy_NSaGBSpt6X3eLQJ-9pddJsImpiVM5iehFGIKe-EokPnjdrTTQ2LwlmyH0L_FdJe378VaAb8E3LpEX6wXB95w8BnU6Yz2N30sX97Y0U4mG1uRvJzMuFJGlX1MZ4QNseYfWO2PZ_mZ6yCHqFU5CJ49DNzLGnyRf732yDtgQLdHmLUdmNE2yCWAZDlPh4CI-b5LEmKtuAuA";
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
