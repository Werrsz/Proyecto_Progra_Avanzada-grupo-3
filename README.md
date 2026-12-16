# Sistema de Reservas y Préstamo de Recursos Universitarios — Grupo 3

Proyecto final de **SC-701 Programación Avanzada en Web** (Universidad Fidélitas · Propuesta **11.2**).

## 1. Integrantes del grupo y aportes

| Integrante | Correo | Módulos y responsabilidades principales |
|---|---|---|
| **Manuel Antonio Sánchez Venegas** | `msanchez70460@ufide.ac.cr` | Autenticación JWT, roles, CRUD de recursos/características/horarios/bloqueos, Recepción (`RegistroDeUso`), Bitácora (`HistorialReserva`), tarea automática (`NoShow` y expiración de pendientes), regla `RN-09` y pruebas de integración con `WebApplicationFactory`. |
| **Andrés Ignacio Martínez Pérez** | `amartinez60016@ufide.ac.cr` | Catálogo y disponibilidad (`RN-02`), creación de reservas y límites (`RN-03`, concurrencia `RG-04`), calendario semanal (`HU-19`) y de dashboard (`JsonResult`), predicción de riesgo `NoShow` con **ML.NET** (`HU-18`), datos semilla (30+ reservas), Minimal API (`TableroEndpoints`), `CodigoRecursoConstraint` y página estática `estado.html`. |
| **Werner Alonso Trujillo Soza** | `wtrujillo40725@ufide.ac.cr` | Cancelación, Mis reservas y Aprobaciones (`RN-01`, `RN-04`, `RG-01`, `RG-05`), entidad `Aprobacion`, módulo de Sanciones automáticas y manuales (`RN-06`, `RN-07`), reportes CSV (`FileResult`, UTF-8 con BOM) + procedimiento almacenado `sp_ReporteOcupacionPorPeriodo`, `ETag`/`304` + cabeceras de paginación y CI con GitHub Actions. |

## 2. Repositorio
- GitHub: https://github.com/Werrsz/Proyecto_Progra_Avanzada-grupo-3
- Decisiones de arquitectura y diseño: ver [DECISIONES.md](DECISIONES.md).

## 3. Resumen del sistema
Sistema empresarial en capas para gestionar la reserva y préstamo de salas, laboratorios y equipo audiovisual universitarios. Controla acceso por roles (`Administrador`, `Aprobador`, `Usuario`, `Recepcion`), disponibilidad por horarios/bloqueos/capacidad, límites semanales y de duración, aprobaciones, registro de entrega y devolución, bitácora inmodificable, sanciones automáticas/manuales, reportes CSV y predicción informativa de riesgo de ausencia (`NoShow`) con ML.NET.

## 4. Arquitectura

El sistema se divide en **dos soluciones independientes** que se comunican únicamente por **HTTP + JSON**:

```
┌────────────────────────┐   HTTP + JSON (JWT)   ┌─────────────────────────┐
│  SistemasReservaWeb    │ ────────────────────▶ │   SistemasReserva.API   │
│  (MVC + IHttpClient)   │                       │  Controllers + Minimal  │
└────────────────────────┘                       └───────────┬─────────────┘
                                                             │
                                                             ▼
┌────────────────────────┐                       ┌─────────────────────────┐
│     Abstracciones      │ ◀──────────────────── │          Flujo          │
│ Modelos, DTOs, Interf. │                       │  Reglas, Validadores,   │
│   Excepciones, Opc.    │                       │         ML.NET          │
└────────────────────────┘                       └───────────┬─────────────┘
            ▲                                                │
            │                                                ▼
┌────────────────────────┐                       ┌─────────────────────────┐
│  SistemasReserva.Pruebas│                      │           DA            │
│ xUnit + WebAppFactory  │                       │  EF Core + SQL Server   │
└────────────────────────┘                       └─────────────────────────┘
```

| Solución | Proyecto | Responsabilidad |
|---|---|---|
| `SistemasReserva` | `Abstracciones` | Modelos de dominio, enums, DTOs, interfaces de DA/Flujo, excepciones de dominio y opciones (`IOptions`). |
| `SistemasReserva` | `DA` | `ContextoDb` (EF Core), configuraciones Fluent API, migraciones, datos semilla y repositorios. |
| `SistemasReserva` | `Flujo` | Reglas de negocio (`RN-01` a `RN-09`, `RG-01` a `RG-05`), validadores, ML.NET, generación CSV y tareas programadas. |
| `SistemasReserva` | `SistemasReserva.API` | Controladores REST, Minimal API, `ManejadorExcepcionesGlobal`, JWT, Scalar, `BackgroundService` y `wwwroot`. |
| `SistemasReserva` | `SistemasReserva.Pruebas` | Pruebas unitarias de `Flujo` (con Moq) y pruebas de integración del API con `WebApplicationFactory<Program>`. |
| `SistemasReservaWeb` | `SistemasReserva.Web` | Interfaz MVC independiente con Razor, cookies HttpOnly para el JWT y clientes tipados HTTP. |

## 5. Paquetes NuGet principales

| Proyecto | Paquete | Para qué |
|---|---|---|
| `SistemasReserva.API` | `Microsoft.AspNetCore.Authentication.JwtBearer` | Autenticación y validación de tokens JWT. |
| `SistemasReserva.API` | `Microsoft.AspNetCore.OpenApi` / `Scalar.AspNetCore` | Especificación OpenAPI y documentación interactiva en `/scalar/v1`. |
| `DA` | `Microsoft.EntityFrameworkCore.SqlServer` / `Design` | Acceso a datos contra SQL Server y migraciones versionadas. |
| `Flujo` | `Microsoft.ML` | Modelo de clasificación binaria (`SdcaLogisticRegression`) para riesgo de `NoShow`. |
| `SistemasReserva.Pruebas` | `xunit`, `Moq`, `Microsoft.AspNetCore.Mvc.Testing` | Pruebas unitarias de `Flujo` y pruebas de integración con `WebApplicationFactory`. |

## 6. Principios SOLID y patrones de diseño aplicados

- **Single Responsibility (SRP)**: cada validador de negocio tiene una única regla, por ejemplo `ValidadorDisponibilidadRecurso` (`RN-02`) en `Flujo/Implementaciones/Validadores/ValidadorDisponibilidadRecurso.cs` y `ValidadorSancionActiva` (`RN-06`) en `ValidadorSancionActiva.cs`.
- **Open/Closed (OCP)**: `ManejadorExcepcionesGlobal` (`SistemasReserva.API/Manejadores/ManejadorExcepcionesGlobal.cs`) traduce la jerarquía `ExcepcionDominio` a `ProblemDetails` según el tipo de excepción sin modificar controladores existentes al agregar nuevas excepciones.
- **Liskov Substitution (LSP)**: en `SistemasReserva.Pruebas/Integracion/FabricaApi.cs`, los dobles en memoria (`ReservaDaEnMemoria`, `SancionDaEnMemoria`, etc.) sustituyen transparentemente a los repositorios EF Core reales respetando los contratos de `Abstracciones`.
- **Interface Segregation (ISP)**: las interfaces de `DA` y `Flujo` están segregadas por caso de uso (`IReservaDa`, `IReservaConsultaDa`, `IReservaSeguimientoDa`, `IBitacoraReservaDa`).
- **Dependency Inversion (DIP)**: `Flujo` depende exclusivamente de interfaces (`IReservaDa`, `ISancionDa`, `TimeProvider`) inyectadas por constructor, nunca de `ContextoDb` ni implementaciones concretas.
- **Patrones aplicados**:
  - **Repository & Unit of Work**: `ReservaDa`, `SancionDa` y `TransaccionDa` (`DA/Implementaciones/TransaccionDa/TransaccionDa.cs`).
  - **Typed HttpClient + DelegatingHandler**: `ApiClienteBase` y `TokenJwtHandler` (`SistemasReserva.Web/Seguridad/TokenJwtHandler.cs`).
  - **Options Pattern**: `JwtOpciones`, `ReservasOpciones`, `RecepcionOpciones`, `SancionesOpciones`, `ReportesOpciones`, `TareaReservasOpciones`.
  - **Post-Redirect-Get (PRG)**: `ReservasController.Crear` y acciones de aprobación/cancelación en `SistemasReserva.Web`.

## 7. Cumplimiento de requisitos técnicos (Sección 5)

| Semana | Tema | Dónde se cumple en el código |
|---|---|---|
| 1 a 3 | Modelos, validaciones, MVC, Razor | `DataAnnotations` en DTOs/ViewModels; validación personalizada en `SancionCrearDto`/formularios; `@Html.AntiForgeryToken` automático en Tag Helpers; DTOs dedicados sin over-posting. |
| 4 | Protocolo HTTP, Status, Headers | Códigos `200, 201, 204, 400, 401, 403, 404, 409`; `ProblemDetails` en `ManejadorExcepcionesGlobal.cs`; `ETag`/`304` y cabeceras `X-Total-Count`, `X-Page`, `X-Page-Size`, `X-Total-Pages` en `RespuestasHttp.cs` y `SancionController.cs`. |
| 5 | Enrutamiento, Minimal API, estáticos | Restricción personalizada `CodigoRecursoConstraint` (`IRouteConstraint`); 3 endpoints Minimal API (`MapGet`/`MapPost`) en `Endpoints/TableroEndpoints.cs`; página estática `SistemasReserva.API/wwwroot/estado.html`. |
| 6 | EF Core, migraciones, SP, SQL Server | `ContextoDb` con migraciones en `DA/Migrations/`; procedimiento almacenado `dbo.sp_ReporteOcupacionPorPeriodo` en `20261216193845_SancionesYReportes.cs` invocado con `FromSqlInterpolated` en `ReporteDa.cs`. |
| 8 | Fluent API, async, CSV, semilla | Configuraciones `IEntityTypeConfiguration<T>` en `DA/Configuraciones/` (1:N, M:N con `Cantidad` en `RecursoCaracteristica`, índices únicos, enums como `string`); controladores async; 4 reportes CSV en `ReporteController.cs` (`GeneradorCsv.cs`); 30+ reservas semilla en `SemillaReservas.cs`. |
| 9 | Layouts, parciales, ViewData, ML.NET | `_Layout.cshtml`, `_MenuPrincipal.cshtml`, `_HistorialReserva.cshtml`, `ViewData`; predicción de `NoShow` con `Microsoft.ML` en `PrediccionNoShowFlujo.cs`. |
| 10 | DI, ciclos de vida, View Injection, excepciones | Ciclos `Singleton`/`Scoped`/`Transient` justificados en `Program.cs`; `@inject IServicioMenu` en `_MenuPrincipal.cshtml`; jerarquía `ExcepcionDominio` + `ManejadorExcepcionesGlobal`. |
| 11 | Action Results (`JsonResult`, `FileResult`, PRG) | `JsonResult` en `HomeController.EventosCalendario` y `CalendarioController.Semana`; `FileResult` en `ReportesController.Descargar`; PRG en `ReservasController`. |
| 12 | `IConfiguration`, `Options`, listas, Tag Helpers | `appsettings.json` + `user-secrets` + variables de entorno; `IOptions<T>` con `ValidateOnStart()`; búsqueda, orden y paginación en `Recursos`, `Reservas`, `Aprobaciones`, `Sanciones`. |

## 8. Cómo ejecutar el sistema

### 1. Base de datos (SQL Server en Docker)
```bash
docker run -d --name sistemasreserva-sql -e ACCEPT_EULA=Y \
  -e "MSSQL_SA_PASSWORD=<una-contraseña-segura>" \
  -p 127.0.0.1:14330:1433 mcr.microsoft.com/mssql/server:2022-latest
```

### 2. Secretos del API (no van en el repositorio)
```bash
cd SistemasReserva/SistemasReserva.API
dotnet user-secrets set "ConnectionStrings:DefaultConnection" \
  "Server=localhost,14330;Database=SistemasReservaDb;User Id=sa;Password=<una-contraseña-segura>;TrustServerCertificate=True;"
dotnet user-secrets set "Jwt:Clave" "$(openssl rand -base64 48)"
```
En producción se configuran mediante variables de entorno (`ConnectionStrings__DefaultConnection`, `Jwt__Clave`).

### 3. Migraciones
```bash
cd SistemasReserva
dotnet ef database update -p DA -s SistemasReserva.API
```

### 4. Ejecutar
```bash
dotnet run --project SistemasReserva/SistemasReserva.API --launch-profile http        # http://localhost:5219 (Scalar: /scalar/v1, Estado: /estado.html)
dotnet run --project SistemasReservaWeb/SistemasReserva.Web --launch-profile http     # http://localhost:5082
```

### 5. Pruebas
```bash
dotnet test SistemasReserva/SistemasReserva.slnx
```

## 9. Usuarios de prueba

Todos con la contraseña `Reservas#2026`.

| Rol | Correo |
|---|---|
| Administrador | `admin@reservas.test` |
| Aprobador | `aprobador@reservas.test` |
| Usuario | `usuario@reservas.test` |
| Recepción | `recepcion@reservas.test` |

## 10. Declaración de uso de IA
El grupo utilizó asistentes de IA como herramienta de apoyo para acelerar la redacción de código repetitivo, generación de casos de prueba unitarios/integración, revisión de estilos de interfaz y documentación. Todo el código entregado fue revisado, probado, integrado y comprendido por los integrantes del grupo para garantizar el cumplimiento de la arquitectura en capas y las reglas de negocio del curso.
