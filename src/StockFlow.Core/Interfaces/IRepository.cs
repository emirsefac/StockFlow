using System.Linq.Expressions;
using StockFlow.Core.Entities;

namespace StockFlow.Core.Interfaces;

/// <summary>Generic repository — temel CRUD işlemlerini soyutlar.</summary>
public interface IRepository<T> where T : BaseEntity
{
    Task<T?> GetByIdAsync(int id);
    Task<IReadOnlyList<T>> GetAllAsync();
    Task<IReadOnlyList<T>> FindAsync(Expression<Func<T, bool>> predicate);
    Task AddAsync(T entity);
    void Update(T entity);
    void Remove(T entity);
}
