
using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Interfaces;
using Infrastructure.Repositories;
using Infrastructure.Data;


namespace Infrastructure;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _ctx;

    public UnitOfWork(AppDbContext ctx)
    {
        _ctx = ctx;
        TiposProducto = new GenericRepository<TipoProducto>(_ctx);
        Productos = new GenericRepository<ExpProducto>(_ctx);
        ErpProductos = new GenericRepository<ErpProducto>(_ctx);
        Categorias = new GenericRepository<Categoria>(_ctx);
        ProductosCategorias = new GenericRepository<ProductoCategoria>(_ctx);
        CodigosBarras = new GenericRepository<CodigoBarra>(_ctx);
        Ventas = new GenericRepository<VentaExpress>(_ctx);
    }

    public IGenericRepository<TipoProducto> TiposProducto { get; }
    public IGenericRepository<ExpProducto> Productos { get; }
    public IGenericRepository<ErpProducto> ErpProductos { get; }
    public IGenericRepository<Categoria> Categorias { get; }
    public IGenericRepository<ProductoCategoria> ProductosCategorias { get; }
    public IGenericRepository<CodigoBarra> CodigosBarras { get; }
    public IGenericRepository<VentaExpress> Ventas { get; }

    public Task<int> SaveChangesAsync(CancellationToken ct = default) => _ctx.SaveChangesAsync(ct);
    public ValueTask DisposeAsync() => _ctx.DisposeAsync();
}
