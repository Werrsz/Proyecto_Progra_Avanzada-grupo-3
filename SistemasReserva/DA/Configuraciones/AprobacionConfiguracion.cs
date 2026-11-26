using Abstracciones.Modelos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DA.Configuraciones;

public class AprobacionConfiguracion : IEntityTypeConfiguration<Aprobacion>
{
    public void Configure(EntityTypeBuilder<Aprobacion> builder)
    {
        builder.ToTable("Aprobaciones");
        builder.HasKey(a => a.IdAprobacion);

        builder.Property(a => a.Aprobada).IsRequired();
        builder.Property(a => a.Comentario).HasMaxLength(500);
        builder.Property(a => a.Fecha).IsRequired();

        builder.HasIndex(a => a.IdReserva);

        // Restrict: las decisiones no se borran en cascada.
        builder.HasOne<Reserva>().WithMany().HasForeignKey(a => a.IdReserva).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(a => a.Aprobador).WithMany().HasForeignKey(a => a.IdAprobador).OnDelete(DeleteBehavior.Restrict);
    }
}