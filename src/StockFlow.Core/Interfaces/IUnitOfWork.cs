using StockFlow.Core.Entities;

namespace StockFlow.Core.Interfaces;

/// <summary>
/// Unit of Work — tüm repository'leri tek transaction altında toplar,
/// SaveChanges ile değişiklikleri atomik olarak kaydeder.
/// </summary>
public interface IUnitOfWork : IDisposable
{
    IRepository<Product> Products { get; }
    IRepository<Category> Categories { get; }
    IRepository<Supplier> Suppliers { get; }
    IRepository<StockMovement> StockMovements { get; }
    IRepository<User> Users { get; }
    IRepository<AuditLog> AuditLogs { get; }

    Task<int> SaveChangesAsync();
}
