namespace StockFlow.Core.Entities;

/// <summary>Tedarikçi firma bilgisi.</summary>
public class Supplier : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? ContactPerson { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }

    public ICollection<Product> Products { get; set; } = new List<Product>();
}
