using Abstracciones.Modelos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DA.Configuraciones;

public class SancionConfiguracion : IEntityTypeConfiguration<Sancion>
{
    public void Configure(EntityTypeBuilder<Sancion> builder)
    {
        builder.ToTable("Sanciones", t =>
            t.HasCheckConstraint("CK_Sanciones_Rango", "[FechaFin] > [FechaInicio]"));
        builder.HasKey(s => s.IdSancion);

        builder.Property(s => s.Motivo).IsRequired().HasMaxLength(500);
        builder.Property(s => s.FechaInicio).IsRequired();
        builder.Property(s => s.FechaFin).IsRequired();
        builder.Property(s => s.Activo).IsRequired();

        // Conversión de enum: se guarda el nombre ("Automatica") en lugar del número.
        builder.Property(s => s.Tipo).HasConversion<string>().HasMaxLength(20).IsRequired();

        // Restrict: una sanción nunca se borra en cascada al tocar al usuario o al registro de uso (se conserva el historial).
        builder.HasOne(s => s.Sancionado).WithMany().HasForeignKey(s => s.IdSancionado).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(s => s.Sancionador).WithMany().HasForeignKey(s => s.IdSancionador).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(s => s.UsuarioLevanto).WithMany().HasForeignKey(s => s.IdUsuarioLevanto).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(s => s.Registro).WithMany().HasForeignKey(s => s.IdRegistro).OnDelete(DeleteBehavior.Restrict);

        // RN-06: la consulta que se hace en cada reserva es "¿tiene este usuario una sanción activa?".
        builder.HasIndex(s => new { s.IdSancionado, s.Activo });

        // Una devolución origina como máximo una sanción. El filtro es necesario: SQL Server trata los NULL (sanciones
        // automáticas) como iguales en un índice único y solo dejaría una.
        builder.HasIndex(s => s.IdRegistro).IsUnique().HasFilter("[IdRegistro] IS NOT NULL");
    }
}
