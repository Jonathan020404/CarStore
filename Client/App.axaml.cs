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
            config.LicenseKey = "eyJhbGciOiJSUzI1NiIsImtpZCI6Ikx1Y2t5UGVubnlTb2Z0d2FyZUxpY2Vuc2VLZXkvYmJiMTNhY2I1OTkwNGQ4OWI0Y2IxYzg1ZjA4OGNjZjkiLCJ0eXAiOiJKV1QifQ.eyJpc3MiOiJodHRwczovL2x1Y2t5cGVubnlzb2Z0d2FyZS5jb20iLCJhdWQiOiJMdWNreVBlbm55U29mdHdhcmUiLCJleHAiOiIxODMwMzg0MDAwIiwiaWF0IjoiMTc5NjI4NTMyOCIsImFjY291bnRfaWQiOiIwMWEyM2FmMjBhZjM3ZGZjYjJiZGM5NTJlN2Y0YTdiNSIsImN1c3RvbWVyX2lkIjoiMDFhMjNhZjIwYWYzN2RmY2IyYmRjOTUyZTdmNGE3YjUiLCJzdWJfaWQiOiItIiwiZWRpdGlvbiI6IjAiLCJ0eXBlIjoiMiIsInRlcm1fZW5kIjoiMTgyNzc5MjAwMCJ9.b4dI7qlenWwK7UT2aPnOi3v_8oz9igokBBT4ZtWQ5xg2aZWn5AHhT-OZcUjA4kRY4xpJNKey8iTBQmrcdbjbVzGn_yDB_rwWJhXLMuR8H0kS8pIVdr7JPz5WVu7ipqC7L6Wp6LfZXWObd251p0vphGW2p5Y3vfwr_fvOFUGnd7l43S_1ajYykrsL17iYJcTu2jR9qnJqcmGo0gbufUjrEwVDVW8j5fVXG8-mFMZVvIEOlfzUzFxBZZ9LG1G6Tg8Hh1i8Sqg0Wq40b6Xnk1iHTtDPOUtOmP3VaMveIoyMhlyfzEJiuYaveSh94sddb0tdPWugIgYv1j7482bZvIoBeQ";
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
