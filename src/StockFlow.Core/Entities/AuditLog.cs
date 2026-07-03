namespace StockFlow.Core.Entities;

/// <summary>
/// Denetim kaydı: kim, ne zaman, hangi kayıt üzerinde ne yaptı.
/// Kurumsal yazılımlarda değişikliklerin izlenebilirliği için zorunludur.
/// </summary>
public class AuditLog : BaseEntity
{
    public int UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;      // Örn: "Ürün Eklendi", "Giriş Yapıldı"
    public string EntityName { get; set; } = string.Empty;  // Örn: "Product"
    public string? Details { get; set; }
}
