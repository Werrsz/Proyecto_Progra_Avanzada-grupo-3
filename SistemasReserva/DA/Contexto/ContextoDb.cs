using Abstracciones.Modelos;
using Abstracciones.Modelos.Reportes;
using Microsoft.EntityFrameworkCore;

namespace DA.Contexto;

public class ContextoDb(DbContextOptions<ContextoDb> options) : DbContext(options)
{
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Rol> Roles => Set<Rol>();
    public DbSet<Recurso> Recursos => Set<Recurso>();
    public DbSet<Caracteristica> Caracteristicas => Set<Caracteristica>();
    public DbSet<RecursoCaracteristica> RecursoCaracteristicas => Set<RecursoCaracteristica>();
    public DbSet<HorarioRecurso> HorariosRecurso => Set<HorarioRecurso>();
    public DbSet<Bloqueo> Bloqueos => Set<Bloqueo>();
    public DbSet<RecursoAprobador> RecursoAprobadores => Set<RecursoAprobador>();
    public DbSet<Reserva> Reservas => Set<Reserva>();
    public DbSet<BitacoraReserva> BitacorasReserva => Set<BitacoraReserva>();
    public DbSet<Aprobacion> Aprobaciones => Set<Aprobacion>();
    public DbSet<RegistroDeUso> RegistrosUso => Set<RegistroDeUso>();
    public DbSet<Sancion> Sanciones => Set<Sancion>();
    public DbSet<OcupacionRecursoFila> OcupacionRecursoFilas => Set<OcupacionRecursoFila>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Cada entidad se configura con Fluent API en DA/Configuraciones (IEntityTypeConfiguration<T>).
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ContextoDb).Assembly);
    }
}
