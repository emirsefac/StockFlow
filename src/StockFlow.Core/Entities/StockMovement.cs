using StockFlow.Core.Enums;

namespace StockFlow.Core.Entities;

/// <summary>
/// Her stok giriş/çıkış/düzeltme kaydı. Depo hareketlerinin izlenebilir geçmişini oluşturur.
/// </summary>
public class StockMovement : BaseEntity
{
    public int ProductId { get; set; }
    public Product? Product { get; set; }

    public MovementType Type { get; set; }
    public int Quantity { get; set; }

    /// <summary>Hareket sonrası oluşan yeni stok miktarı (denetim için).</summary>
    public int ResultingQuantity { get; set; }

    public decimal? UnitPrice { get; set; }
    public string? Note { get; set; }

    /// <summary>Hareketi yapan kullanıcı.</summary>
    public int UserId { get; set; }
    public User? User { get; set; }
}
