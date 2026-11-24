using Abstracciones.Modelos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using static DA.Configuraciones.DatosSemilla;

namespace DA.Configuraciones;

/// <summary>Aprobadores responsables de cada recurso (RN-09).</summary>
public class RecursoAprobadorConfiguracion : IEntityTypeConfiguration<RecursoAprobador>
{
    public void Configure(EntityTypeBuilder<RecursoAprobador> builder)
    {
        builder.ToTable("RecursoAprobadores");
        builder.HasKey(ra => new { ra.IdRecurso, ra.IdUsuario });

        // Restrict: no se puede borrar un usuario que es responsable de un recurso.
        builder.HasOne(ra => ra.Usuario)
            .WithMany()
            .HasForeignKey(ra => ra.IdUsuario)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasData(RecursosConAprobacion.Select(idRecurso =>
            new RecursoAprobador { IdRecurso = idRecurso, IdUsuario = IdUsuarioAprobador }));
    }
}
