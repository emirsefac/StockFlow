using System.Windows.Input;
using Microsoft.Extensions.DependencyInjection;
using StockFlow.Application.Interfaces;
using StockFlow.Core.Enums;
using StockFlow.Desktop.Mvvm;

namespace StockFlow.Desktop.ViewModels;

/// <summary>Ana pencere kabuğu — üst menüden ekranlar arası geçişi yönetir.</summary>
public class MainViewModel : ViewModelBase
{
    private readonly IServiceProvider _sp;
    private readonly ISessionService _session;

    public MainViewModel(IServiceProvider sp, ISessionService session)
    {
        _sp = sp;
        _session = session;

        NavigateCommand = new RelayCommand(p => Navigate(p as string));
        Navigate("Dashboard"); // açılışta gösterge paneli
    }

    public string UserFullName => _session.Current?.FullName ?? "";
    public string RoleName => _session.Current?.Role switch
    {
        UserRole.Admin => "Yönetici",
        UserRole.WarehouseManager => "Depo Sorumlusu",
        UserRole.Viewer => "Görüntüleyici",
        _ => ""
    };

    /// <summary>Yönetici veya depo sorumlusu ürün/stok düzenleyebilir; izleyici düzenleyemez.</summary>
    public bool CanManage => _session.IsInRole(UserRole.Admin, UserRole.WarehouseManager);

    /// <summary>Denetim kaydı sadece yöneticiye görünür.</summary>
    public bool IsAdmin => _session.IsInRole(UserRole.Admin);

    private ViewModelBase? _current;
    public ViewModelBase? CurrentViewModel
    {
        get => _current;
        set => SetProperty(ref _current, value);
    }

    private string _activePage = "Dashboard";
    public string ActivePage
    {
        get => _activePage;
        set => SetProperty(ref _activePage, value);
    }

    public ICommand NavigateCommand { get; }

    private void Navigate(string? page)
    {
        if (string.IsNullOrEmpty(page)) return;
        ActivePage = page;

        CurrentViewModel = page switch
        {
            "Dashboard" => _sp.GetRequiredService<DashboardViewModel>(),
            "Products" => _sp.GetRequiredService<ProductsViewModel>(),
            "Stock" => _sp.GetRequiredService<StockMovementsViewModel>(),
            "Reports" => _sp.GetRequiredService<ReportsViewModel>(),
            "Audit" => _sp.GetRequiredService<AuditViewModel>(),
            _ => CurrentViewModel
        };
    }
}
