using Abstracciones.Modelos;
using Microsoft.EntityFrameworkCore;

namespace DA.Contexto;

public class ContextoDb : DbContext
{
    public ContextoDb(DbContextOptions<ContextoDb> options) : base(options){}
    
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Rol>  Rols => Set<Rol>();
    public DbSet<Recurso> Recursos => Set<Recurso>();
}