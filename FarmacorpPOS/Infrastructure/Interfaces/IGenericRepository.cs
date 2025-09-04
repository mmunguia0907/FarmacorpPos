using System.Linq.Expressions;

namespace Infrastructure.Interfaces;

public interface IGenericRepository<T> where T : class
{
    Task<T> AddAsync(T entity, CancellationToken ct = default);
    Task<T?> GetByIdAsync(object id, CancellationToken ct = default);
    IQueryable<T> Query(Expression<Func<T, bool>>? filter = null,
                        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
                        string includeProps = "");
    void Update(T entity);
    void Remove(T entity);
}
