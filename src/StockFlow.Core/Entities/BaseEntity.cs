namespace StockFlow.Core.Entities;

/// <summary>
/// Tüm entity'lerin ortak alanlarını içeren temel sınıf.
/// Denetim (audit) için oluşturulma/güncellenme bilgisi taşır.
/// </summary>
public abstract class BaseEntity
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime? UpdatedAt { get; set; }
    public bool IsDeleted { get; set; }
}
