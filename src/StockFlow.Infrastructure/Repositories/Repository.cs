using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using StockFlow.Core.Entities;
using StockFlow.Core.Interfaces;
using StockFlow.Infrastructure.Data;

namespace StockFlow.Infrastructure.Repositories;

/// <summary>Generic repository'nin EF Core implementasyonu.</summary>
public class Repository<T> : IRepository<T> where T : BaseEntity
{
    protected readonly StockFlowDbContext Db;
    protected readonly DbSet<T> Set;

    public Repository(StockFlowDbContext db)
    {
        Db = db;
        Set = db.Set<T>();
    }

    public async Task<T?> GetByIdAsync(int id) => await Set.FindAsync(id);

    public async Task<IReadOnlyList<T>> GetAllAsync() => await Set.ToListAsync();

    public async Task<IReadOnlyList<T>> FindAsync(Expression<Func<T, bool>> predicate)
        => await Set.Where(predicate).ToListAsync();

    public async Task AddAsync(T entity) => await Set.AddAsync(entity);

    public void Update(T entity)
    {
        entity.UpdatedAt = DateTime.Now;
        Set.Update(entity);
    }

    public void Remove(T entity)
    {
        // Kalıcı silme yerine soft-delete uygula (kurumsal veri güvenliği)
        entity.IsDeleted = true;
        entity.UpdatedAt = DateTime.Now;
        Set.Update(entity);
    }
}
