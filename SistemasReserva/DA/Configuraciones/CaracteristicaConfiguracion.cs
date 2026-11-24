using Abstracciones.Modelos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DA.Configuraciones;

public class CaracteristicaConfiguracion : IEntityTypeConfiguration<Caracteristica>
{
    public void Configure(EntityTypeBuilder<Caracteristica> builder)
    {
        builder.ToTable("Caracteristicas");
        builder.HasKey(c => c.IdCaracteristica);
        builder.Property(c => c.Nombre).IsRequired().HasMaxLength(100);
        builder.HasIndex(c => c.Nombre).IsUnique();

        builder.HasData(
            new Caracteristica { IdCaracteristica = 1, Nombre = "Proyector" },
            new Caracteristica { IdCaracteristica = 2, Nombre = "Aire acondicionado" },
            new Caracteristica { IdCaracteristica = 3, Nombre = "Pizarra" },
            new Caracteristica { IdCaracteristica = 4, Nombre = "Computadora" },
            new Caracteristica { IdCaracteristica = 5, Nombre = "Sistema de sonido" },
            new Caracteristica { IdCaracteristica = 6, Nombre = "Videoconferencia" });
    }
}
