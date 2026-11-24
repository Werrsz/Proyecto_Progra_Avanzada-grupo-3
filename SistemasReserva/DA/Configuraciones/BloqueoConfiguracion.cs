using Abstracciones.Modelos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DA.Configuraciones;

public class BloqueoConfiguracion : IEntityTypeConfiguration<Bloqueo>
{
    public void Configure(EntityTypeBuilder<Bloqueo> builder)
    {
        builder.ToTable("Bloqueos", t =>
            t.HasCheckConstraint("CK_Bloqueos_Rango", "[Fin] > [Inicio]"));
        builder.HasKey(b => b.IdBloqueo);
        builder.Property(b => b.Motivo).IsRequired().HasMaxLength(250);
        builder.HasIndex(b => new { b.IdRecurso, b.Inicio, b.Fin });

        builder.HasData(new Bloqueo
        {
            IdBloqueo = 1,
            IdRecurso = 4,
            Inicio = new DateTime(2026, 12, 7, 7, 0, 0),
            Fin = new DateTime(2026, 12, 7, 13, 0, 0),
            Motivo = "Mantenimiento preventivo de equipos"
        });
    }
}
