using Abstracciones.Modelos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DA.Configuraciones;

public class BitacoraReservaConfiguracion : IEntityTypeConfiguration<BitacoraReserva>
{
    public void Configure(EntityTypeBuilder<BitacoraReserva> builder)
    {
        builder.ToTable("BitacorasReserva");
        builder.HasKey(b => b.IdBitacora);

        builder.Property(b => b.EstadoAnterior).HasConversion<string>().HasMaxLength(20);
        builder.Property(b => b.EstadoNuevo).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(b => b.Comentario).HasMaxLength(500);
        builder.Property(b => b.Fecha).IsRequired();

        builder.HasIndex(b => new { b.IdReserva, b.Fecha });

        // Restrict en ambos lados: la bitácora no se borra en cascada. El usuario es opcional (nulo = Sistema).
        builder.HasOne<Reserva>().WithMany().HasForeignKey(b => b.IdReserva).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(b => b.Usuario).WithMany().HasForeignKey(b => b.IdUsuario).OnDelete(DeleteBehavior.Restrict);
    }
}
