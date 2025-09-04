using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class ExpProductoConfiguration : IEntityTypeConfiguration<ExpProducto>
{
    public void Configure(EntityTypeBuilder<ExpProducto> b)
    {
        b.ToTable("ExpProductos");
        b.HasKey(x => x.IdProducto);
        b.Property(x => x.Nombre).IsRequired().HasMaxLength(200);
        b.Property(x => x.Precio).HasColumnType("decimal(18,2)");

        b.HasOne(x => x.TipoProducto)
         .WithMany(t => t.Productos)
         .HasForeignKey(x => x.IdTipoProducto)
         .OnDelete(DeleteBehavior.Restrict);

        b.HasOne(x => x.ErpProducto)
         .WithOne(e => e.Producto)
         .HasForeignKey<ErpProducto>(e => e.IdProducto)
         .OnDelete(DeleteBehavior.Cascade);
    }
}
