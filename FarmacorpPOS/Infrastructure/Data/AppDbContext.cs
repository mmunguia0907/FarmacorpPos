using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<TipoProducto> TiposProducto => Set<TipoProducto>();
    public DbSet<ExpProducto> ExpProductos => Set<ExpProducto>();
    public DbSet<ErpProducto> ErpProductos => Set<ErpProducto>();
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<ProductoCategoria> ProductosCategorias => Set<ProductoCategoria>();
    public DbSet<CodigoBarra> CodigosBarras => Set<CodigoBarra>();
    public DbSet<VentaExpress> VentasExpress => Set<VentaExpress>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
