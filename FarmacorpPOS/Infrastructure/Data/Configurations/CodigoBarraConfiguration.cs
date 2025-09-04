using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class CodigoBarraConfiguration : IEntityTypeConfiguration<CodigoBarra>
{
    public void Configure(EntityTypeBuilder<CodigoBarra> b)
    {
        b.ToTable("CodigosBarras");
        b.HasKey(x => x.IdCodigoBarra);
        b.Property(x => x.UniqueCodigo).IsRequired().HasMaxLength(64);

        b.HasOne(x => x.Producto)
         .WithMany(p => p.CodigosBarras)
         .HasForeignKey(x => x.IdProducto)
         .OnDelete(DeleteBehavior.Cascade);

        b.HasIndex(x => x.UniqueCodigo).IsUnique();
    }
}
