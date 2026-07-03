using StockFlow.Application.Common;
using StockFlow.Application.DTOs;
using StockFlow.Core.Entities;

namespace StockFlow.Application.Interfaces;

/// <summary>Kimlik doğrulama servisi (BCrypt ile şifre doğrulama).</summary>
public interface IAuthService
{
    Task<Result<CurrentUser>> LoginAsync(string username, string password);
}

/// <summary>Giriş yapmış kullanıcının oturumunu tutan servis (singleton).</summary>
public interface ISessionService
{
    CurrentUser? Current { get; }
    void SetCurrent(CurrentUser user);
    void Clear();
    bool IsInRole(params Core.Enums.UserRole[] roles);
}

/// <summary>Ürün yönetimi işlemleri.</summary>
public interface IProductService
{
    Task<IReadOnlyList<Product>> GetAllAsync();
    Task<IReadOnlyList<Product>> GetCriticalAsync();
    Task<Result> CreateAsync(Product product);
    Task<Result> UpdateAsync(Product product);
    Task<Result> DeleteAsync(int productId);
    Task<IReadOnlyList<Category>> GetCategoriesAsync();
    Task<IReadOnlyList<Supplier>> GetSuppliersAsync();
}

/// <summary>Stok giriş/çıkış işlemleri — ürün miktarını günceller ve hareketi loglar.</summary>
public interface IStockService
{
    Task<Result> RegisterMovementAsync(StockMovementRequest request);
    Task<IReadOnlyList<StockMovement>> GetRecentMovementsAsync(int count = 100);
}

/// <summary>Raporlama servisi.</summary>
public interface IReportService
{
    Task<DashboardStats> GetDashboardStatsAsync();
    Task<IReadOnlyList<StockReportRow>> GetStockReportAsync();
}

/// <summary>Denetim (audit) kaydı yazma servisi.</summary>
public interface IAuditService
{
    Task LogAsync(string action, string entityName, string? details = null);
    Task<IReadOnlyList<AuditLog>> GetRecentAsync(int count = 200);
}
