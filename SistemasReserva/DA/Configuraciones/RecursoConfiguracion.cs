using Abstracciones.Enums;
using Abstracciones.Modelos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using static DA.Configuraciones.DatosSemilla;

namespace DA.Configuraciones;

public class RecursoConfiguracion : IEntityTypeConfiguration<Recurso>
{
    public void Configure(EntityTypeBuilder<Recurso> builder)
    {
        builder.ToTable("Recursos");
        builder.HasKey(r => r.IdRecurso);
        builder.Property(r => r.Codigo).IsRequired().HasMaxLength(20);
        builder.Property(r => r.Nombre).IsRequired().HasMaxLength(150);
        builder.Property(r => r.Ubicacion).HasMaxLength(200);
        builder.Property(r => r.Activo).HasDefaultValue(true);

        // Conversión de enum: se guarda el nombre ("Sala") en lugar del número, más legible en la base.
        builder.Property(r => r.Tipo).HasConversion<string>().HasMaxLength(30);

        builder.HasIndex(r => r.Codigo).IsUnique();

        // Las colecciones dependen del recurso: si se elimina el recurso se eliminan con él.
        builder.HasMany(r => r.Caracteristicas).WithOne().HasForeignKey(rc => rc.IdRecurso).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(r => r.Horarios).WithOne().HasForeignKey(h => h.IdRecurso).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(r => r.Bloqueos).WithOne().HasForeignKey(b => b.IdRecurso).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(r => r.Aprobadores).WithOne().HasForeignKey(a => a.IdRecurso).OnDelete(DeleteBehavior.Cascade);

        builder.HasData(
            Semilla(1, "SALA-101", "Sala de estudio 101", TipoRecurso.Sala, 8, "Biblioteca, piso 1"),
            Semilla(2, "SALA-205", "Sala de reuniones 205", TipoRecurso.Sala, 12, "Edificio A, piso 2"),
            Semilla(3, "AUD-001", "Auditorio principal", TipoRecurso.Sala, 120, "Edificio central"),
            Semilla(4, "LAB-INF1", "Laboratorio de informática 1", TipoRecurso.Laboratorio, 30, "Edificio B, piso 1"),
            Semilla(5, "LAB-QUI1", "Laboratorio de química", TipoRecurso.Laboratorio, 24, "Edificio C, piso 1"),
            Semilla(6, "AV-PROY01", "Proyector portátil 01", TipoRecurso.EquipoAudiovisual, 1, "Préstamos audiovisuales"),
            Semilla(7, "AV-CAM01", "Cámara de video 4K", TipoRecurso.EquipoAudiovisual, 1, "Préstamos audiovisuales"),
            Semilla(8, "AV-PARL01", "Kit de parlantes", TipoRecurso.EquipoAudiovisual, 1, "Préstamos audiovisuales"));
    }

    private static Recurso Semilla(int id, string codigo, string nombre, TipoRecurso tipo, int capacidad, string ubicacion) => new()
    {
        IdRecurso = id,
        Codigo = codigo,
        Nombre = nombre,
        Tipo = tipo,
        Capacidad = capacidad,
        Ubicacion = ubicacion,
        RequiereAprobacion = RecursosConAprobacion.Contains(id),
        Activo = true
    };
}
