using Domain.Entities;

namespace Infrastructure.Interfaces;

public interface IUnitOfWork : IAsyncDisposable
{
    IGenericRepository<TipoProducto> TiposProducto { get; }
    IGenericRepository<ExpProducto> Productos { get; }
    IGenericRepository<ErpProducto> ErpProductos { get; }
    IGenericRepository<Categoria> Categorias { get; }
    IGenericRepository<ProductoCategoria> ProductosCategorias { get; }
    IGenericRepository<CodigoBarra> CodigosBarras { get; }
    IGenericRepository<VentaExpress> Ventas { get; }

    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
