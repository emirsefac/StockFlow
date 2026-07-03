using Microsoft.EntityFrameworkCore;
using StockFlow.Application.DTOs;
using StockFlow.Application.Interfaces;
using StockFlow.Infrastructure.Data;

namespace StockFlow.Infrastructure.Services;

/// <summary>Dashboard ve stok raporlarını üreten servis.</summary>
public class ReportService : IReportService
{
    private readonly StockFlowDbContext _db;

    public ReportService(StockFlowDbContext db) => _db = db;

    public async Task<DashboardStats> GetDashboardStatsAsync()
    {
        var today = DateTime.Today;

        var totalProducts = await _db.Products.CountAsync();
        var totalCategories = await _db.Categories.CountAsync();
        var criticalCount = await _db.Products.CountAsync(p => p.Quantity <= p.CriticalLevel);
        var stockValue = await _db.Products.SumAsync(p => (decimal?)(p.Quantity * p.PurchasePrice)) ?? 0m;
        var todayMovements = await _db.StockMovements.CountAsync(m => m.CreatedAt >= today);

        return new DashboardStats(totalProducts, totalCategories, criticalCount, stockValue, todayMovements);
    }

    public async Task<IReadOnlyList<StockReportRow>> GetStockReportAsync()
        => await _db.Products
            .Include(p => p.Category)
            .OrderByDescending(p => p.Quantity * p.PurchasePrice)
            .Select(p => new StockReportRow(
                p.SKU,
                p.Name,
                p.Category != null ? p.Category.Name : "-",
                p.Quantity,
                p.CriticalLevel,
                p.Quantity * p.PurchasePrice,
                p.Quantity <= p.CriticalLevel))
            .ToListAsync();
}
