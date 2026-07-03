using StockFlow.Core.Enums;

namespace StockFlow.Application.DTOs;

/// <summary>Giriş yapmış kullanıcının oturum bilgisi.</summary>
public record CurrentUser(int Id, string FullName, string Username, UserRole Role);

/// <summary>Dashboard özet istatistikleri.</summary>
public record DashboardStats(
    int TotalProducts,
    int TotalCategories,
    int CriticalStockCount,
    decimal TotalStockValue,
    int TodayMovements);

/// <summary>Stok raporu satırı.</summary>
public record StockReportRow(
    string SKU,
    string ProductName,
    string Category,
    int Quantity,
    int CriticalLevel,
    decimal StockValue,
    bool IsBelowCritical);

/// <summary>Yeni stok hareketi isteği.</summary>
public record StockMovementRequest(
    int ProductId,
    MovementType Type,
    int Quantity,
    decimal? UnitPrice,
    string? Note);
