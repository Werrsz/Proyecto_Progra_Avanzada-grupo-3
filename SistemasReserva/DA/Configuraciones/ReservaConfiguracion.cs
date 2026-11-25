using Abstracciones.Modelos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DA.Configuraciones;

public class ReservaConfiguracion : IEntityTypeConfiguration<Reserva>
{
    public void Configure(EntityTypeBuilder<Reserva> builder)
    {
        builder.ToTable("Reservas", t =>
            t.HasCheckConstraint("CK_Reservas_Rango", "[FechaFin] > [FechaInicio]"));
        builder.HasKey(r => r.IdReserva);

        builder.Property(r => r.Motivo).HasMaxLength(500);
        builder.Property(r => r.FechaCreacion).IsRequired();

        // Conversión de enum: se guarda el nombre ("Aprobada") en lugar del número.
        builder.Property(r => r.Estado).HasConversion<string>().HasMaxLength(20).IsRequired();

        // Concurrencia optimista: SQL Server cambia la columna rowversion en cada UPDATE.
        // Si dos usuarios modifican la misma reserva, el segundo SaveChanges lanza DbUpdateConcurrencyException.
        builder.Property(r => r.Version).IsRowVersion();

        // Restrict: una reserva nunca se borra en cascada al borrar su recurso o su usuario (se conserva el historial).
        builder.HasOne(r => r.Recurso).WithMany().HasForeignKey(r => r.IdRecurso).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(r => r.Usuario).WithMany().HasForeignKey(r => r.IdUsuarioSolicita).OnDelete(DeleteBehavior.Restrict);

        // Índices de las consultas de RN-01 (por recurso y fecha) y RN-03 (por usuario y fecha).
        builder.HasIndex(r => new { r.IdRecurso, r.FechaInicio, r.FechaFin });
        builder.HasIndex(r => new { r.IdUsuarioSolicita, r.FechaInicio });
    }
}
