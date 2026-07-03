using System.Collections.ObjectModel;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Input;
using Microsoft.Win32;
using StockFlow.Application.DTOs;
using StockFlow.Application.Interfaces;
using StockFlow.Desktop.Mvvm;

namespace StockFlow.Desktop.ViewModels;

public class ReportsViewModel : ViewModelBase
{
    private readonly IReportService _reports;

    public ReportsViewModel(IReportService reports)
    {
        _reports = reports;
        RefreshCommand = new AsyncRelayCommand(_ => LoadAsync());
        ExportCsvCommand = new RelayCommand(_ => ExportCsv(), _ => Rows.Count > 0);
        _ = LoadAsync();
    }

    public ObservableCollection<StockReportRow> Rows { get; } = new();

    private decimal _totalValue;
    public decimal TotalValue { get => _totalValue; set => SetProperty(ref _totalValue, value); }

    public ICommand RefreshCommand { get; }
    public ICommand ExportCsvCommand { get; }

    private async Task LoadAsync()
    {
        Rows.Clear();
        foreach (var r in await _reports.GetStockReportAsync()) Rows.Add(r);
        TotalValue = Rows.Sum(r => r.StockValue);
    }

    private void ExportCsv()
    {
        var dialog = new SaveFileDialog
        {
            Filter = "CSV Dosyası (*.csv)|*.csv",
            FileName = $"stok-raporu-{DateTime.Now:yyyyMMdd}.csv"
        };
        if (dialog.ShowDialog() != true) return;

        var sb = new StringBuilder();
        sb.AppendLine("SKU;Ürün;Kategori;Miktar;Kritik Seviye;Stok Değeri;Kritik mi");
        foreach (var r in Rows)
            sb.AppendLine($"{r.SKU};{r.ProductName};{r.Category};{r.Quantity};{r.CriticalLevel};{r.StockValue:0.00};{(r.IsBelowCritical ? "EVET" : "Hayır")}");

        File.WriteAllText(dialog.FileName, sb.ToString(), Encoding.UTF8);
        MessageBox.Show("Rapor CSV olarak kaydedildi.", "Bilgi", MessageBoxButton.OK, MessageBoxImage.Information);
    }
}
