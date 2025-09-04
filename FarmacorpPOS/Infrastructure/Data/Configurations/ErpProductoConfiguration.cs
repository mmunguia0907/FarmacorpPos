using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class ErpProductoConfiguration : IEntityTypeConfiguration<ErpProducto>
{
    public void Configure(EntityTypeBuilder<ErpProducto> b)
    {
        b.ToTable("ErpProductos");
        b.HasKey(x => x.IdProducto);
        b.Property(x => x.Costo).HasColumnType("decimal(18,2)");
        b.Property(x => x.UniqueCodigo).IsRequired().HasMaxLength(64);
        b.Property(x => x.FechaRegistro).HasDefaultValueSql("GETUTCDATE()");
    }
}
