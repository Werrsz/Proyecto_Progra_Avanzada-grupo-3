using Abstracciones.Constantes;
using Abstracciones.Interfaces.DA.IAprobacionDA;
using Abstracciones.Interfaces.DA.IBitacoraReservaDA;
using Abstracciones.Interfaces.DA.IRecursoAprobadorDA;
using Abstracciones.Interfaces.DA.IRecursoDA;
using Abstracciones.Interfaces.DA.IRegistroUsoDA;
using Abstracciones.Interfaces.DA.IReservaConsultaDA;
using Abstracciones.Interfaces.DA.IReservaDA;
using Abstracciones.Interfaces.DA.IReservaSeguimientoDA;
using Abstracciones.Interfaces.DA.IReporteDA;
using Abstracciones.Interfaces.DA.ISancionDA;
using Abstracciones.Interfaces.DA.ITransaccionDA;
using Abstracciones.Interfaces.DA.IUsuarioDA;
using Abstracciones.Modelos;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Moq;
using SistemasReserva.API.Seguridad;

namespace SistemasReserva.Pruebas.Integracion;

/// <summary>
/// Levanta el API real en memoria. Se reemplaza solo la capa DA por dobles en memoria; el resto (controladores, JWT,
/// autorización por roles, manejador global de excepciones, ProblemDetails y las reglas de Flujo) es el de producción.
/// </summary>
public sealed class FabricaApi : WebApplicationFactory<Program>
{
    public DatosEnMemoria Datos { get; } = new();

    static FabricaApi()
    {
        // Variables de entorno: el API las lee igual que en producción, así las pruebas no dependen de user-secrets
        // (que en el CI no existen) ni de ningún secreto real.
        Environment.SetEnvironmentVariable("Jwt__Clave", "clave-solo-para-pruebas-de-integracion-0123456789");
        Environment.SetEnvironmentVariable("Jwt__Emisor", "SistemasReserva.API");
        Environment.SetEnvironmentVariable("Jwt__Audiencia", "SistemasReserva.Web");
        Environment.SetEnvironmentVariable("ConnectionStrings__DefaultConnection",
            "Server=(local);Database=NoSeUsaEnPruebas;Trusted_Connection=True;TrustServerCertificate=True;");
    }

    public FabricaApi()
    {
        var hash = new HasherContrasena().Hashear(DatosEnMemoria.Contrasena);
        (int Id, string Nombre, string Correo, string Rol)[] usuarios =
        [
            (1, "Admin de Prueba", "admin@reservas.test", Roles.Administrador),
            (2, "Aprobador de Prueba", "aprobador@reservas.test", Roles.Aprobador),
            (3, "Usuario de Prueba", "usuario@reservas.test", Roles.Usuario),
            (4, "Recepción de Prueba", "recepcion@reservas.test", Roles.Recepcion)
        ];

        foreach (var u in usuarios)
            Datos.Usuarios.Add(new Usuario
            {
                IdUsuario = u.Id, Nombre = u.Nombre, Correo = u.Correo, Identificacion = $"ID-{u.Id}",
                PasswordHash = hash, IdRol = u.Id, Rol = new Rol { IdRol = u.Id, Nombre = u.Rol }, Activo = true
            });
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("TareaReservas:Habilitada", "false"); // la tarea automática se prueba en Flujo

        builder.ConfigureServices(servicios =>
        {
            Reemplazar<IUsuarioDa>(servicios, new UsuarioDaEnMemoria(Datos));
            Reemplazar<IReservaDa>(servicios, new ReservaDaEnMemoria(Datos));
            Reemplazar<IBitacoraReservaDa>(servicios, new BitacoraDaEnMemoria(Datos));
            Reemplazar<IAprobacionDa>(servicios, new AprobacionDaEnMemoria(Datos));
            Reemplazar<IRegistroUsoDa>(servicios, new RegistroUsoDaEnMemoria(Datos));
            Reemplazar<IReservaConsultaDa>(servicios, new ReservaConsultaDaEnMemoria(Datos));
            Reemplazar<IReservaSeguimientoDa>(servicios, new ReservaSeguimientoDaEnMemoria(Datos));
            Reemplazar<IRecursoDa>(servicios, new RecursoDaEnMemoria(Datos));
            Reemplazar<ITransaccionDa>(servicios, new TransaccionDaEnMemoria());
            Reemplazar<IRecursoAprobadorDa>(servicios, Mock.Of<IRecursoAprobadorDa>());
            Reemplazar<ISancionDa>(servicios, new SancionDaEnMemoria(Datos));
            Reemplazar<IReporteDa>(servicios, new ReporteDaEnMemoria());
        });
    }

    private static void Reemplazar<T>(IServiceCollection servicios, T doble) where T : class
    {
        servicios.RemoveAll<T>();
        servicios.AddSingleton(doble);
    }
}
