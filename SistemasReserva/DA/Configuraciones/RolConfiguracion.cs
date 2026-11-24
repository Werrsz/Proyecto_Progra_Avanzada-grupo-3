using Abstracciones.Modelos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DA.Configuraciones;

public class RolConfiguracion : IEntityTypeConfiguration<Rol>
{
    public void Configure(EntityTypeBuilder<Rol> builder)
    {
        builder.ToTable("Roles");
        builder.HasKey(r => r.IdRol);
        builder.Property(r => r.Nombre).IsRequired().HasMaxLength(50);
        builder.HasIndex(r => r.Nombre).IsUnique();

        builder.HasData(DatosSemilla.Roles.Select(r => new Rol { IdRol = r.Id, Nombre = r.Nombre }));
    }
}
