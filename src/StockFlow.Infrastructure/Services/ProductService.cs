using Microsoft.EntityFrameworkCore;
using StockFlow.Application.Common;
using StockFlow.Application.Interfaces;
using StockFlow.Core.Entities;
using StockFlow.Infrastructure.Data;

namespace StockFlow.Infrastructure.Services;

/// <summary>Ürün CRUD işlemleri; her değişiklik denetim kaydına yazılır.</summary>
public class ProductService : IProductService
{
    private readonly StockFlowDbContext _db;
    private readonly IAuditService _audit;

    public ProductService(StockFlowDbContext db, IAuditService audit)
    {
        _db = db;
        _audit = audit;
    }

    public async Task<IReadOnlyList<Product>> GetAllAsync()
        => await _db.Products
            .Include(p => p.Category)
            .Include(p => p.Supplier)
            .OrderBy(p => p.Name)
            .ToListAsync();

    public async Task<IReadOnlyList<Product>> GetCriticalAsync()
        => await _db.Products
            .Include(p => p.Category)
            .Where(p => p.Quantity <= p.CriticalLevel)
            .OrderBy(p => p.Quantity)
            .ToListAsync();

    public async Task<Result> CreateAsync(Product product)
    {
        if (await _db.Products.AnyAsync(p => p.SKU == product.SKU))
            return Result.Fail($"'{product.SKU}' stok kodu zaten kullanımda.");

        _db.Products.Add(product);
        await _db.SaveChangesAsync();
        await _audit.LogAsync("Ürün Eklendi", nameof(Product), $"{product.SKU} - {product.Name}");
        return Result.Ok();
    }

    public async Task<Result> UpdateAsync(Product product)
    {
        var exists = await _db.Products.AnyAsync(p => p.Id == product.Id);
        if (!exists) return Result.Fail("Ürün bulunamadı.");

        product.UpdatedAt = DateTime.Now;
        _db.Products.Update(product);
        await _db.SaveChangesAsync();
        await _audit.LogAsync("Ürün Güncellendi", nameof(Product), $"{product.SKU} - {product.Name}");
        return Result.Ok();
    }

    public async Task<Result> DeleteAsync(int productId)
    {
        var product = await _db.Products.FindAsync(productId);
        if (product is null) return Result.Fail("Ürün bulunamadı.");

        product.IsDeleted = true; // soft-delete
        product.UpdatedAt = DateTime.Now;
        await _db.SaveChangesAsync();
        await _audit.LogAsync("Ürün Silindi", nameof(Product), $"{product.SKU} - {product.Name}");
        return Result.Ok();
    }

    public async Task<IReadOnlyList<Category>> GetCategoriesAsync()
        => await _db.Categories.OrderBy(c => c.Name).ToListAsync();

    public async Task<IReadOnlyList<Supplier>> GetSuppliersAsync()
        => await _db.Suppliers.OrderBy(s => s.Name).ToListAsync();
}
