using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class ProductoCategoriaConfiguration : IEntityTypeConfiguration<ProductoCategoria>
{
    public void Configure(EntityTypeBuilder<ProductoCategoria> b)
    {
        b.ToTable("ProductosCategorias");
        b.HasKey(x => x.IdDetalle);
        b.Property(x => x.FechaCreacion).HasDefaultValueSql("GETUTCDATE()");

        b.HasOne(x => x.Producto)
         .WithMany(p => p.ProductosCategorias)
         .HasForeignKey(x => x.IdProducto)
         .OnDelete(DeleteBehavior.Cascade);

        b.HasOne(x => x.Categoria)
         .WithMany(c => c.ProductosCategorias)
         .HasForeignKey(x => x.IdCategoria)
         .OnDelete(DeleteBehavior.Restrict);

        b.HasIndex(x => new { x.IdProducto, x.IdCategoria }).IsUnique();
    }
}
