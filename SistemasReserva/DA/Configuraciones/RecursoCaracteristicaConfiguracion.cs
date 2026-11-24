using Abstracciones.Modelos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DA.Configuraciones;

/// <summary>Muchos a muchos Recurso–Característica con dato propio (Cantidad).</summary>
public class RecursoCaracteristicaConfiguracion : IEntityTypeConfiguration<RecursoCaracteristica>
{
    public void Configure(EntityTypeBuilder<RecursoCaracteristica> builder)
    {
        builder.ToTable("RecursoCaracteristicas", t =>
            t.HasCheckConstraint("CK_RecursoCaracteristicas_Cantidad", "[Cantidad] > 0"));
        builder.HasKey(rc => new { rc.IdRecurso, rc.IdCaracteristica });

        // Restrict: una característica en uso no se puede borrar.
        builder.HasOne(rc => rc.Caracteristica)
            .WithMany()
            .HasForeignKey(rc => rc.IdCaracteristica)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasData(
            new RecursoCaracteristica { IdRecurso = 1, IdCaracteristica = 3, Cantidad = 1 },
            new RecursoCaracteristica { IdRecurso = 2, IdCaracteristica = 1, Cantidad = 1 },
            new RecursoCaracteristica { IdRecurso = 2, IdCaracteristica = 6, Cantidad = 1 },
            new RecursoCaracteristica { IdRecurso = 3, IdCaracteristica = 1, Cantidad = 2 },
            new RecursoCaracteristica { IdRecurso = 3, IdCaracteristica = 2, Cantidad = 4 },
            new RecursoCaracteristica { IdRecurso = 3, IdCaracteristica = 5, Cantidad = 1 },
            new RecursoCaracteristica { IdRecurso = 4, IdCaracteristica = 4, Cantidad = 30 },
            new RecursoCaracteristica { IdRecurso = 4, IdCaracteristica = 1, Cantidad = 1 },
            new RecursoCaracteristica { IdRecurso = 5, IdCaracteristica = 3, Cantidad = 2 });
    }
}
