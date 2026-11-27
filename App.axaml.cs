using System;
using System.Net.Http;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using HubLink.Services;
using HubLink.ViewModels;
using HubLink.Views;
using Microsoft.Extensions.Configuration;

namespace HubLink;

public partial class App : Application
{
    private static readonly HttpClient SharedHttpClient = new();

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            IShipmentService shipmentService = new ShipmentService(SharedHttpClient, configuration);
            ICsvExportService csvExportService = new CsvExportService();

            desktop.MainWindow = new MainWindow
            {
                DataContext = new MainWindowViewModel(shipmentService, csvExportService)
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}