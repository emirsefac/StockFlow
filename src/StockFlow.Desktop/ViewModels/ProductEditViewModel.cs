using StockFlow.Core.Entities;
using StockFlow.Desktop.Mvvm;

namespace StockFlow.Desktop.ViewModels;

/// <summary>Ürün ekleme/düzenleme diyaloğunun ViewModel'i.</summary>
public class ProductEditViewModel : ViewModelBase
{
    private readonly int _id;

    public ProductEditViewModel(
        IReadOnlyList<Category> categories,
        IReadOnlyList<Supplier> suppliers,
        Product? existing)
    {
        Categories = categories;
        Suppliers = suppliers;

        if (existing is null)
        {
            Title = "Yeni Ürün";
            Unit = "Adet";
            SelectedCategory = categories.FirstOrDefault();
        }
        else
        {
            _id = existing.Id;
            Title = "Ürünü Düzenle";
            SKU = existing.SKU;
            Name = existing.Name;
            Description = existing.Description;
            Unit = existing.Unit;
            PurchasePrice = existing.PurchasePrice;
            SalePrice = existing.SalePrice;
            Quantity = existing.Quantity;
            CriticalLevel = existing.CriticalLevel;
            SelectedCategory = categories.FirstOrDefault(c => c.Id == existing.CategoryId);
            SelectedSupplier = suppliers.FirstOrDefault(s => s.Id == existing.SupplierId);
        }
    }

    public string Title { get; }
    public IReadOnlyList<Category> Categories { get; }
    public IReadOnlyList<Supplier> Suppliers { get; }

    public string SKU { get; set; } = "";
    public string Name { get; set; } = "";
    public string? Description { get; set; }
    public string Unit { get; set; } = "Adet";
    public decimal PurchasePrice { get; set; }
    public decimal SalePrice { get; set; }
    public int Quantity { get; set; }
    public int CriticalLevel { get; set; }
    public Category? SelectedCategory { get; set; }
    public Supplier? SelectedSupplier { get; set; }

    public string? Validate()
    {
        if (string.IsNullOrWhiteSpace(SKU)) return "Stok kodu (SKU) zorunludur.";
        if (string.IsNullOrWhiteSpace(Name)) return "Ürün adı zorunludur.";
        if (SelectedCategory is null) return "Kategori seçiniz.";
        if (PurchasePrice < 0 || SalePrice < 0) return "Fiyatlar negatif olamaz.";
        if (Quantity < 0 || CriticalLevel < 0) return "Miktar/kritik seviye negatif olamaz.";
        return null;
    }

    public Product ToProduct() => new()
    {
        Id = _id,
        SKU = SKU.Trim(),
        Name = Name.Trim(),
        Description = Description,
        Unit = Unit,
        PurchasePrice = PurchasePrice,
        SalePrice = SalePrice,
        Quantity = Quantity,
        CriticalLevel = CriticalLevel,
        CategoryId = SelectedCategory!.Id,
        SupplierId = SelectedSupplier?.Id
    };
}
