using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using StockFlow.Application.Interfaces;
using StockFlow.Core.Entities;
using StockFlow.Core.Enums;
using StockFlow.Desktop.Mvvm;
using StockFlow.Desktop.Views;

namespace StockFlow.Desktop.ViewModels;

public class ProductsViewModel : ViewModelBase
{
    private readonly IProductService _products;
    private readonly ISessionService _session;

    public ProductsViewModel(IProductService products, ISessionService session)
    {
        _products = products;
        _session = session;

        RefreshCommand = new AsyncRelayCommand(_ => LoadAsync());
        AddCommand = new AsyncRelayCommand(_ => AddAsync());
        EditCommand = new AsyncRelayCommand(_ => EditAsync(), _ => SelectedProduct != null);
        DeleteCommand = new AsyncRelayCommand(_ => DeleteAsync(), _ => SelectedProduct != null);

        _ = LoadAsync();
    }

    public ObservableCollection<Product> Products { get; } = new();

    private Product? _selected;
    public Product? SelectedProduct
    {
        get => _selected;
        set => SetProperty(ref _selected, value);
    }

    private string _search = "";
    public string Search
    {
        get => _search;
        set { SetProperty(ref _search, value); _ = LoadAsync(); }
    }

    public bool CanManage => _session.IsInRole(UserRole.Admin, UserRole.WarehouseManager);

    public ICommand RefreshCommand { get; }
    public ICommand AddCommand { get; }
    public ICommand EditCommand { get; }
    public ICommand DeleteCommand { get; }

    private async Task LoadAsync()
    {
        var all = await _products.GetAllAsync();
        var filtered = string.IsNullOrWhiteSpace(Search)
            ? all
            : all.Where(p =>
                p.Name.Contains(Search, StringComparison.OrdinalIgnoreCase) ||
                p.SKU.Contains(Search, StringComparison.OrdinalIgnoreCase)).ToList();

        Products.Clear();
        foreach (var p in filtered) Products.Add(p);
    }

    private async Task AddAsync()
    {
        if (!CanManage) { Deny(); return; }

        var categories = await _products.GetCategoriesAsync();
        var suppliers = await _products.GetSuppliersAsync();
        var vm = new ProductEditViewModel(categories, suppliers, null);

        if (ShowDialog(vm))
        {
            var result = await _products.CreateAsync(vm.ToProduct());
            if (!result.Success) MessageBox.Show(result.Error, "Hata", MessageBoxButton.OK, MessageBoxImage.Warning);
            await LoadAsync();
        }
    }

    private async Task EditAsync()
    {
        if (!CanManage) { Deny(); return; }
        if (SelectedProduct is null) return;

        var categories = await _products.GetCategoriesAsync();
        var suppliers = await _products.GetSuppliersAsync();
        var vm = new ProductEditViewModel(categories, suppliers, SelectedProduct);

        if (ShowDialog(vm))
        {
            var result = await _products.UpdateAsync(vm.ToProduct());
            if (!result.Success) MessageBox.Show(result.Error, "Hata", MessageBoxButton.OK, MessageBoxImage.Warning);
            await LoadAsync();
        }
    }

    private async Task DeleteAsync()
    {
        if (!CanManage) { Deny(); return; }
        if (SelectedProduct is null) return;

        var confirm = MessageBox.Show(
            $"'{SelectedProduct.Name}' ürünü silinsin mi?", "Onay",
            MessageBoxButton.YesNo, MessageBoxImage.Question);

        if (confirm == MessageBoxResult.Yes)
        {
            await _products.DeleteAsync(SelectedProduct.Id);
            await LoadAsync();
        }
    }

    private static bool ShowDialog(ProductEditViewModel vm)
    {
        var win = new ProductEditWindow { DataContext = vm };

        // Sahip pencereyi güvenli seç: açık olan ana kabuk penceresi (kendisi olmasın).
        var owner = System.Windows.Application.Current.Windows
            .OfType<StockFlow.Desktop.MainWindow>()
            .FirstOrDefault();
        if (owner is not null && !ReferenceEquals(owner, win))
            win.Owner = owner;

        return win.ShowDialog() == true;
    }

    private static void Deny() =>
        MessageBox.Show("Bu işlem için yetkiniz yok.", "Yetki", MessageBoxButton.OK, MessageBoxImage.Information);
}
