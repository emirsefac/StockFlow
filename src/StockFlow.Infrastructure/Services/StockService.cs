using Microsoft.EntityFrameworkCore;
using StockFlow.Application.Common;
using StockFlow.Application.DTOs;
using StockFlow.Application.Interfaces;
using StockFlow.Core.Entities;
using StockFlow.Core.Enums;
using StockFlow.Infrastructure.Data;

namespace StockFlow.Infrastructure.Services;

/// <summary>
/// Stok giriş/çıkış işlemleri. Ürün miktarını atomik olarak günceller ve
/// her hareketi StockMovement olarak izlenebilir şekilde kaydeder.
/// </summary>
public class StockService : IStockService
{
    private readonly StockFlowDbContext _db;
    private readonly ISessionService _session;
    private readonly IAuditService _audit;

    public StockService(StockFlowDbContext db, ISessionService session, IAuditService audit)
    {
        _db = db;
        _session = session;
        _audit = audit;
    }

    public async Task<Result> RegisterMovementAsync(StockMovementRequest request)
    {
        if (request.Quantity <= 0)
            return Result.Fail("Miktar 0'dan büyük olmalıdır.");

        var product = await _db.Products.FindAsync(request.ProductId);
        if (product is null)
            return Result.Fail("Ürün bulunamadı.");

        int newQuantity = request.Type switch
        {
            MovementType.In => product.Quantity + request.Quantity,
            MovementType.Out => product.Quantity - request.Quantity,
            MovementType.Adjustment => request.Quantity, // sayım sonucu yeni miktar
            _ => product.Quantity
        };

        if (newQuantity < 0)
            return Result.Fail($"Stok yetersiz. Mevcut: {product.Quantity}, çıkış: {request.Quantity}.");

        product.Quantity = newQuantity;
        product.UpdatedAt = DateTime.Now;

        _db.StockMovements.Add(new StockMovement
        {
            ProductId = product.Id,
            Type = request.Type,
            Quantity = request.Quantity,
            ResultingQuantity = newQuantity,
            UnitPrice = request.UnitPrice,
            Note = request.Note,
            UserId = _session.Current?.Id ?? 0
        });

        await _db.SaveChangesAsync();
        await _audit.LogAsync(
            $"Stok Hareketi ({request.Type})",
            nameof(StockMovement),
            $"{product.SKU} • {request.Quantity} • yeni stok: {newQuantity}");

        return Result.Ok();
    }

    public async Task<IReadOnlyList<StockMovement>> GetRecentMovementsAsync(int count = 100)
        => await _db.StockMovements
            .AsNoTracking()
            .Include(m => m.Product)
            .Include(m => m.User)
            .OrderByDescending(m => m.CreatedAt)
            .Take(count)
            .ToListAsync();
}
