using Abstracciones.Modelos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using static DA.Configuraciones.DatosSemilla;

namespace DA.Configuraciones;

public class UsuarioConfiguracion : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.ToTable("Usuarios");
        builder.HasKey(u => u.IdUsuario);
        builder.Property(u => u.Nombre).IsRequired().HasMaxLength(255);
        builder.Property(u => u.Identificacion).IsRequired().HasMaxLength(50);
        builder.Property(u => u.Correo).IsRequired().HasMaxLength(255);
        builder.Property(u => u.PasswordHash).IsRequired().HasMaxLength(500);
        builder.Property(u => u.Activo).HasDefaultValue(true);

        builder.HasIndex(u => u.Correo).IsUnique();
        builder.HasIndex(u => u.Identificacion).IsUnique();

        // Restrict: borrar un rol con usuarios debe fallar, no borrar a los usuarios en cascada.
        builder.HasOne(u => u.Rol)
            .WithMany()
            .HasForeignKey(u => u.IdRol)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasData(
            Semilla(IdUsuarioAdministrador, "Administrador de Prueba", "100000001", "admin@reservas.test", IdRolAdministrador),
            Semilla(IdUsuarioAprobador, "Aprobador de Prueba", "100000002", "aprobador@reservas.test", IdRolAprobador),
            Semilla(IdUsuarioUsuario, "Usuario de Prueba", "100000003", "usuario@reservas.test", IdRolUsuario),
            Semilla(IdUsuarioRecepcion, "Recepción de Prueba", "100000004", "recepcion@reservas.test", IdRolRecepcion));
    }

    private static Usuario Semilla(int id, string nombre, string identificacion, string correo, int idRol) => new()
    {
        IdUsuario = id,
        Nombre = nombre,
        Identificacion = identificacion,
        Correo = correo,
        PasswordHash = HashContrasenaPrueba,
        IdRol = idRol,
        Activo = true
    };
}
