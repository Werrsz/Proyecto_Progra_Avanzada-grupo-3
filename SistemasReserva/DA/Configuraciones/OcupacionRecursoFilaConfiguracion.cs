using Abstracciones.Modelos.Reportes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DA.Configuraciones;

/// <summary>
/// Entidad sin llave para leer el resultado del procedimiento almacenado sp_ReporteOcupacionPorPeriodo con FromSql.
/// ToView(null) la deja sin tabla ni vista: las migraciones no crean nada para ella.
/// </summary>
public class OcupacionRecursoFilaConfiguracion : IEntityTypeConfiguration<OcupacionRecursoFila>
{
    public void Configure(EntityTypeBuilder<OcupacionRecursoFila> builder)
    {
        builder.HasNoKey();
        builder.ToView(null);
        builder.Property(f => f.HorasReservadas).HasPrecision(10, 2);
    }
}
