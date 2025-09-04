using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class CategoriaConfiguration : IEntityTypeConfiguration<Categoria>
{
    public void Configure(EntityTypeBuilder<Categoria> b)
    {
        b.ToTable("Categorias");
        b.HasKey(x => x.IdCategoria);
        b.Property(x => x.Descripcion).IsRequired().HasMaxLength(150);

        b.HasOne(x => x.CategoriaPadre)
         .WithMany(p => p.Hijos)
         .HasForeignKey(x => x.IdCategoriaPadre)
         .OnDelete(DeleteBehavior.Restrict);
    }
}
