

using Infrastructure.Data;
using Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Infrastructure.Repositories;

public class GenericRepository<T> : IGenericRepository<T> where T : class
{
    protected readonly AppDbContext _ctx;
    protected readonly DbSet<T> _db;

    public GenericRepository(AppDbContext ctx)
    {
        _ctx = ctx;
        _db = _ctx.Set<T>();
    }

    public async Task<T> AddAsync(T entity, CancellationToken ct = default)
    {
        var e = (await _db.AddAsync(entity, ct)).Entity;
        return e;
    }

    public async Task<T?> GetByIdAsync(object id, CancellationToken ct = default)
    {
        return await _db.FindAsync(new[] { id }, ct);
    }

    public IQueryable<T> Query(Expression<Func<T, bool>>? filter = null,
                               Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
                               string includeProps = "")
    {
        IQueryable<T> q = _db;
        if (filter != null) q = q.Where(filter);
        foreach (var inc in includeProps.Split(',', StringSplitOptions.RemoveEmptyEntries))
        {
            q = q.Include(inc.Trim());
        }
        return orderBy != null ? orderBy(q) : q;
    }

    public void Update(T entity) => _db.Update(entity);
    public void Remove(T entity) => _db.Remove(entity);
}
