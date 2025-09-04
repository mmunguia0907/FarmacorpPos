using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class VentaExpressConfiguration : IEntityTypeConfiguration<VentaExpress>
{
    public void Configure(EntityTypeBuilder<VentaExpress> b)
    {
        b.ToTable("VentaExpress");
        b.HasKey(x => x.Id);
        b.Property(x => x.Precio).HasColumnType("decimal(18,2)");
        b.Property(x => x.Descuento).HasColumnType("decimal(18,2)");
        b.Property(x => x.Total).HasColumnType("decimal(18,2)");

        b.HasOne(x => x.ProductoRef)
         .WithMany(p => p.Ventas)
         .HasForeignKey(x => x.IdProducto)
         .OnDelete(DeleteBehavior.Restrict);
    }
}
