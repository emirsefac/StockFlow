using System.Collections.ObjectModel;
using System.Windows.Input;
using StockFlow.Application.Interfaces;
using StockFlow.Core.Entities;
using StockFlow.Desktop.Mvvm;

namespace StockFlow.Desktop.ViewModels;

public class AuditViewModel : ViewModelBase
{
    private readonly IAuditService _audit;

    public AuditViewModel(IAuditService audit)
    {
        _audit = audit;
        RefreshCommand = new AsyncRelayCommand(_ => LoadAsync());
        _ = LoadAsync();
    }

    public ObservableCollection<AuditLog> Logs { get; } = new();
    public ICommand RefreshCommand { get; }

    private async Task LoadAsync()
    {
        Logs.Clear();
        foreach (var log in await _audit.GetRecentAsync()) Logs.Add(log);
    }
}
