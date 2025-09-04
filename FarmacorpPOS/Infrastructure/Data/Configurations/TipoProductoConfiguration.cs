using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class TipoProductoConfiguration : IEntityTypeConfiguration<TipoProducto>
{
    public void Configure(EntityTypeBuilder<TipoProducto> b)
    {
        b.ToTable("TiposProducto");
        b.HasKey(x => x.IdTipoProducto);
        b.Property(x => x.Descripcion).IsRequired().HasMaxLength(150);
    }
}
