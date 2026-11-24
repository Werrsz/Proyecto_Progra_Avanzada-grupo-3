using Abstracciones.Modelos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using static DA.Configuraciones.DatosSemilla;

namespace DA.Configuraciones;

public class HorarioRecursoConfiguracion : IEntityTypeConfiguration<HorarioRecurso>
{
    public void Configure(EntityTypeBuilder<HorarioRecurso> builder)
    {
        builder.ToTable("HorariosRecurso", t =>
            t.HasCheckConstraint("CK_HorariosRecurso_Rango", "[HoraCierre] > [HoraApertura]"));
        builder.HasKey(h => h.IdHorario);
        builder.Property(h => h.DiaSemana).HasConversion<string>().HasMaxLength(10);

        // Un solo horario por día para cada recurso.
        builder.HasIndex(h => new { h.IdRecurso, h.DiaSemana }).IsUnique();

        // Semilla: todos los recursos abren de lunes a viernes de 07:00 a 21:00 y el sábado de 08:00 a 12:00.
        var horarios = new List<HorarioRecurso>();
        var id = 1;
        for (var idRecurso = 1; idRecurso <= CantidadRecursos; idRecurso++)
        {
            foreach (var dia in new[] { DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday })
                horarios.Add(new HorarioRecurso { IdHorario = id++, IdRecurso = idRecurso, DiaSemana = dia, HoraApertura = new TimeOnly(7, 0), HoraCierre = new TimeOnly(21, 0) });

            horarios.Add(new HorarioRecurso { IdHorario = id++, IdRecurso = idRecurso, DiaSemana = DayOfWeek.Saturday, HoraApertura = new TimeOnly(8, 0), HoraCierre = new TimeOnly(12, 0) });
        }
        builder.HasData(horarios);
    }
}
