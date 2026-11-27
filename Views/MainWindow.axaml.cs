using Avalonia.Controls;
using Avalonia.Platform.Storage;
using HubLink.ViewModels;

namespace HubLink.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        Opened += async (_, _) =>
        {
            if (DataContext is MainWindowViewModel vm)
            {
                vm.RequestSaveFilePathAsync = async () =>
                {
                    var file = await StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
                    {
                        Title = "Export Shipments CSV",
                        DefaultExtension = "csv",
                        SuggestedFileName = $"hublink_{vm.BranchCode}_{vm.SelectedStatusFilter.ToLower()}.csv"
                    });
                    return file?.Path.LocalPath;
                };

                await vm.LoadShipmentsCommand.ExecuteAsync(null);
            }
        };
    }
}