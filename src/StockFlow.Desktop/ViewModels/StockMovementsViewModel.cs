using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using StockFlow.Application.DTOs;
using StockFlow.Application.Interfaces;
using StockFlow.Core.Entities;
using StockFlow.Core.Enums;
using StockFlow.Desktop.Mvvm;

namespace StockFlow.Desktop.ViewModels;

public class StockMovementsViewModel : ViewModelBase
{
    private readonly IStockService _stock;
    private readonly IProductService _products;
    private readonly ISessionService _session;

    public StockMovementsViewModel(IStockService stock, IProductService products, ISessionService session)
    {
        _stock = stock;
        _products = products;
        _session = session;

        MovementTypes = new[] { MovementType.In, MovementType.Out, MovementType.Adjustment };
        SelectedType = MovementType.In;

        SaveCommand = new AsyncRelayCommand(_ => SaveAsync(), _ => CanManage);
        RefreshCommand = new AsyncRelayCommand(_ => LoadAsync());

        _ = LoadAsync();
    }

    public ObservableCollection<StockMovement> Movements { get; } = new();
    public ObservableCollection<Product> ProductList { get; } = new();
    public IReadOnlyList<MovementType> MovementTypes { get; }

    public bool CanManage => _session.IsInRole(UserRole.Admin, UserRole.WarehouseManager);

    private Product? _selectedProduct;
    public Product? SelectedProduct { get => _selectedProduct; set => SetProperty(ref _selectedProduct, value); }

    private MovementType _selectedType;
    public MovementType SelectedType { get => _selectedType; set => SetProperty(ref _selectedType, value); }

    private int _quantity = 1;
    public int Quantity { get => _quantity; set => SetProperty(ref _quantity, value); }

    private decimal? _unitPrice;
    public decimal? UnitPrice { get => _unitPrice; set => SetProperty(ref _unitPrice, value); }

    private string? _note;
    public string? Note { get => _note; set => SetProperty(ref _note, value); }

    public ICommand SaveCommand { get; }
    public ICommand RefreshCommand { get; }

    private async Task LoadAsync()
    {
        ProductList.Clear();
        foreach (var p in await _products.GetAllAsync()) ProductList.Add(p);
        SelectedProduct ??= ProductList.FirstOrDefault();

        Movements.Clear();
        foreach (var m in await _stock.GetRecentMovementsAsync()) Movements.Add(m);
    }

    private async Task SaveAsync()
    {
        if (SelectedProduct is null)
        {
            MessageBox.Show("Ürün seçiniz.", "Uyarı", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var request = new StockMovementRequest(SelectedProduct.Id, SelectedType, Quantity, UnitPrice, Note);
        var result = await _stock.RegisterMovementAsync(request);

        if (!result.Success)
        {
            MessageBox.Show(result.Error, "Hata", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        Quantity = 1;
        UnitPrice = null;
        Note = null;
        await LoadAsync();
    }
}
