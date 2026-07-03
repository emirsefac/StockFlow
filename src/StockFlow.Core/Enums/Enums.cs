namespace StockFlow.Core.Enums;

/// <summary>Kullanıcı rolleri — rol tabanlı yetkilendirme için.</summary>
public enum UserRole
{
    Admin = 1,          // Tüm yetkiler
    WarehouseManager = 2, // Depo sorumlusu: ürün + stok yönetimi
    Viewer = 3          // Sadece görüntüleme ve rapor
}

/// <summary>Stok hareket türü.</summary>
public enum MovementType
{
    In = 1,      // Giriş (satın alma, iade)
    Out = 2,     // Çıkış (satış, fire)
    Adjustment = 3 // Sayım düzeltmesi
}

/// <summary>Sipariş/irsaliye türü.</summary>
public enum OrderType
{
    Purchase = 1, // Tedarikçiden alım
    Sale = 2      // Müşteriye satış
}

/// <summary>Sipariş durumu.</summary>
public enum OrderStatus
{
    Draft = 1,
    Confirmed = 2,
    Completed = 3,
    Cancelled = 4
}
