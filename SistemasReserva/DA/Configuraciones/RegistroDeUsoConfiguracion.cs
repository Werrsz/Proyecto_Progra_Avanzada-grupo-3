using Abstracciones.Modelos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DA.Configuraciones;

public class RegistroDeUsoConfiguracion : IEntityTypeConfiguration<RegistroDeUso>
{
    public void Configure(EntityTypeBuilder<RegistroDeUso> builder)
    {
        builder.ToTable("RegistrosUso", t =>
            t.HasCheckConstraint("CK_RegistrosUso_Devolucion", "[Devolucion] IS NULL OR [Devolucion] >= [Entrega]"));
        builder.HasKey(r => r.IdRegistro);

        builder.Property(r => r.Entrega).IsRequired();
        builder.Property(r => r.Observacion).HasMaxLength(500);
        builder.Property(r => r.RequiereRevision).IsRequired();

        // Conversión de enum: se guarda el nombre ("Danado") en lugar del número.
        builder.Property(r => r.EstadoDevolucion).HasConversion<string>().HasMaxLength(20);

        // Una reserva tiene como máximo un registro de uso: WithOne crea además un índice único sobre IdReserva.
        // Restrict: el registro nunca se borra en cascada al tocar la reserva o el usuario (se conserva el historial).
        builder.HasOne(r => r.Reserva).WithOne().HasForeignKey<RegistroDeUso>(r => r.IdReserva).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(r => r.UsuarioRecepcion).WithMany().HasForeignKey(r => r.IdUsuarioRecepcion).OnDelete(DeleteBehavior.Restrict);

        // Para la lista de devoluciones que esperan revisión del administrador.
        builder.HasIndex(r => r.RequiereRevision);
    }
}
