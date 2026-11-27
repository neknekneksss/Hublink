using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HubLink.Models;
using HubLink.Services;

namespace HubLink.ViewModels;

public partial class MainWindowViewModel : ObservableObject
{
    private readonly IShipmentService _shipmentService;
    private readonly ICsvExportService _csvExportService;
    private List<Shipment> _allBranchShipments = new();

    public ObservableCollection<Shipment> FilteredShipments { get; } = new();
    public List<string> StatusFilterOptions { get; } = new() { "All", "Pending", "InTransit", "Delivered", "Exception" };

    [ObservableProperty] private string _branchCode;
    [ObservableProperty] private string _selectedStatusFilter = "All";
    [ObservableProperty] private bool _isLoading;
    [ObservableProperty] private string _statusMessage = "Ready.";
    [ObservableProperty] private bool _isErrorState;
    [ObservableProperty] private bool _isShowingStaleData;

    [ObservableProperty] private int _totalCount;
    [ObservableProperty] private int _pendingCount;
    [ObservableProperty] private int _inTransitCount;
    [ObservableProperty] private int _deliveredCount;
    [ObservableProperty] private int _exceptionCount;

    public Func<Task<string?>>? RequestSaveFilePathAsync { get; set; }

    public MainWindowViewModel(IShipmentService shipmentService, ICsvExportService csvExportService)
    {
        _shipmentService = shipmentService;
        _csvExportService = csvExportService;
        _branchCode = _shipmentService.ConfiguredBranch;
    }

    partial void OnSelectedStatusFilterChanged(string value) => ApplyFilter();

    private bool CanRefresh() => !IsLoading;

    [RelayCommand(CanExecute = nameof(CanRefresh))]
    public async Task LoadShipmentsAsync()
    {
        IsLoading = true;
        LoadShipmentsCommand.NotifyCanExecuteChanged();
        IsErrorState = false;
        StatusMessage = $"Retrieving shipments for {BranchCode}...";

        try
        {
            var result = await _shipmentService.GetShipmentsAsync();

            if (result.IsSuccess)
            {
                _allBranchShipments = result.Shipments;
                IsShowingStaleData = false;
                IsErrorState = false;
                StatusMessage = result.Message;
                UpdateSummary();
                ApplyFilter();
            }
            else
            {
                IsErrorState = true;
                if (_allBranchShipments.Count > 0)
                {
                    IsShowingStaleData = true;
                    StatusMessage = $"Refresh failed: {result.Message} (Showing previously loaded data)";
                }
                else
                {
                    StatusMessage = $"Error: {result.Message}";
                }
            }
        }
        finally
        {
            IsLoading = false;
            LoadShipmentsCommand.NotifyCanExecuteChanged();
        }
    }

    private void UpdateSummary()
    {
        TotalCount = _allBranchShipments.Count;
        PendingCount = _allBranchShipments.Count(s => s.Status.Equals("Pending", StringComparison.OrdinalIgnoreCase));
        InTransitCount = _allBranchShipments.Count(s => s.Status.Equals("InTransit", StringComparison.OrdinalIgnoreCase));
        DeliveredCount = _allBranchShipments.Count(s => s.Status.Equals("Delivered", StringComparison.OrdinalIgnoreCase));
        ExceptionCount = _allBranchShipments.Count(s => s.Status.Equals("Exception", StringComparison.OrdinalIgnoreCase));
    }

    private void ApplyFilter()
    {
        FilteredShipments.Clear();
        var query = SelectedStatusFilter == "All"
            ? _allBranchShipments
            : _allBranchShipments.Where(s => s.Status.Equals(SelectedStatusFilter, StringComparison.OrdinalIgnoreCase));

        foreach (var item in query)
        {
            FilteredShipments.Add(item);
        }
    }

    [RelayCommand]
    private async Task ExportCsvAsync()
    {
        if (FilteredShipments.Count == 0)
        {
            IsErrorState = true;
            StatusMessage = "Export aborted: No shipment records are currently displayed to export.";
            return;
        }

        if (RequestSaveFilePathAsync == null) return;

        var path = await RequestSaveFilePathAsync();
        if (string.IsNullOrWhiteSpace(path)) return;

        try
        {
            await _csvExportService.ExportShipmentsAsync(path, FilteredShipments);
            IsErrorState = false;
            StatusMessage = $"Successfully exported {FilteredShipments.Count} record(s) to {path}.";
        }
        catch (Exception ex)
        {
            IsErrorState = true;
            StatusMessage = $"CSV export failed: {ex.Message}";
        }
    }
}