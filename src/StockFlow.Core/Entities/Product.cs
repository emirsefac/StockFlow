namespace StockFlow.Core.Entities;

/// <summary>Depoda tutulan ürün/malzeme. Anlık stok miktarını da taşır.</summary>
public class Product : BaseEntity
{
    public string SKU { get; set; } = string.Empty;      // Stok kodu / barkod
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Unit { get; set; } = "Adet";           // Adet, Kg, Litre...
    public decimal PurchasePrice { get; set; }
    public decimal SalePrice { get; set; }

    /// <summary>Anlık stok miktarı (stok hareketleriyle güncellenir).</summary>
    public int Quantity { get; set; }

    /// <summary>Kritik stok seviyesi — altına düşünce uyarı verilir.</summary>
    public int CriticalLevel { get; set; }

    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    public int? SupplierId { get; set; }
    public Supplier? Supplier { get; set; }

    public ICollection<StockMovement> Movements { get; set; } = new List<StockMovement>();

    /// <summary>Kritik seviyenin altında mı? (arayüzde uyarı için)</summary>
    public bool IsBelowCritical => Quantity <= CriticalLevel;
}
