using StockFlow.Core.Entities;
using StockFlow.Core.Interfaces;
using StockFlow.Infrastructure.Data;

namespace StockFlow.Infrastructure.Repositories;

/// <summary>Unit of Work — repository'leri tek DbContext üzerinden yönetir.</summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly StockFlowDbContext _db;

    public UnitOfWork(StockFlowDbContext db)
    {
        _db = db;
        Products = new Repository<Product>(db);
        Categories = new Repository<Category>(db);
        Suppliers = new Repository<Supplier>(db);
        StockMovements = new Repository<StockMovement>(db);
        Users = new Repository<User>(db);
        AuditLogs = new Repository<AuditLog>(db);
    }

    public IRepository<Product> Products { get; }
    public IRepository<Category> Categories { get; }
    public IRepository<Supplier> Suppliers { get; }
    public IRepository<StockMovement> StockMovements { get; }
    public IRepository<User> Users { get; }
    public IRepository<AuditLog> AuditLogs { get; }

    public Task<int> SaveChangesAsync() => _db.SaveChangesAsync();

    public void Dispose() => _db.Dispose();
}
