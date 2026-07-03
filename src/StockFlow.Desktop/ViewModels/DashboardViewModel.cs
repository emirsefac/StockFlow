using System.Collections.ObjectModel;
using StockFlow.Application.DTOs;
using StockFlow.Application.Interfaces;
using StockFlow.Core.Entities;
using StockFlow.Desktop.Mvvm;

namespace StockFlow.Desktop.ViewModels;

public class DashboardViewModel : ViewModelBase
{
    private readonly IReportService _reports;
    private readonly IProductService _products;

    public DashboardViewModel(IReportService reports, IProductService products)
    {
        _reports = reports;
        _products = products;
        _ = LoadAsync();
    }

    private DashboardStats _stats = new(0, 0, 0, 0, 0);
    public DashboardStats Stats
    {
        get => _stats;
        set => SetProperty(ref _stats, value);
    }

    public ObservableCollection<Product> CriticalProducts { get; } = new();

    public bool HasCritical => CriticalProducts.Count > 0;

    private async Task LoadAsync()
    {
        Stats = await _reports.GetDashboardStatsAsync();

        CriticalProducts.Clear();
        foreach (var p in await _products.GetCriticalAsync())
            CriticalProducts.Add(p);

        OnPropertyChanged(nameof(HasCritical));
    }
}
