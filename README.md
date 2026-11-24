# Sistema de Reservas y Préstamo de Recursos Universitarios — Grupo 3

Proyecto final de SC-701 Programación Avanzada en Web (propuesta 11.2).

> Este README cubre por ahora cómo ejecutar el sistema. Las secciones que pide el enunciado (integrantes,
> SOLID, tabla de requisitos, uso de IA, etc.) se completan antes de la entrega final.

## Soluciones

| Solución | Proyectos | Rol |
|---|---|---|
| `SistemasReserva/SistemasReserva.slnx` | `Abstracciones`, `DA`, `Flujo`, `SistemasReserva.API`, `SistemasReserva.Pruebas` | API en capas, datos (EF Core) y pruebas |
| `SistemasReservaWeb/SistemasReservaWeb.slnx` | `SistemasReserva.Web` | Interfaz MVC; consume el API solo por HTTP |

## Cómo ejecutar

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

| Secreto | Para qué |
|---|---|
| `ConnectionStrings:DefaultConnection` | Conexión a SQL Server |
| `Jwt:Clave` | Firma de los tokens JWT (mínimo 32 caracteres) |

En producción se configuran como variables de entorno (`ConnectionStrings__DefaultConnection`, `Jwt__Clave`).

### 3. Migraciones

```bash
cd SistemasReserva
dotnet tool install -g dotnet-ef   # si no está instalado
dotnet ef database update -p DA -s SistemasReserva.API
```

### 4. Ejecutar

```bash
dotnet run --project SistemasReserva/SistemasReserva.API --launch-profile http        # http://localhost:5219  (Scalar: /scalar/v1)
dotnet run --project SistemasReservaWeb/SistemasReserva.Web --launch-profile http     # http://localhost:5082
```

### 5. Pruebas

```bash
dotnet test SistemasReserva/SistemasReserva.slnx
```

## Usuarios de prueba

Todos con la contraseña `Reservas#2026`.

| Rol | Correo |
|---|---|
| Administrador | `admin@reservas.test` |
| Aprobador | `aprobador@reservas.test` |
| Usuario | `usuario@reservas.test` |
| Recepción | `recepcion@reservas.test` |

## Reglas de negocio implementadas

| Regla | Dónde | Pruebas |
|---|---|---|
| RN-02 Dentro del horario, fuera de bloqueos y sin superar la capacidad | `Flujo/Implementaciones/Validadores/ValidadorDisponibilidadRecurso.cs` | `ValidadorDisponibilidadRecursoPruebas` |
| RN-09 (adicional) Un recurso con aprobación necesita un aprobador responsable con rol Aprobador; solo sus responsables aprueban | `Flujo/Implementaciones/Validadores/ValidadorAprobacion.cs` | `ValidadorAprobacionPruebas` |
