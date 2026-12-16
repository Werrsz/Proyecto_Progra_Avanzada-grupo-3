# Decisiones de Arquitectura y Diseño — Grupo 3

Registro de las principales decisiones técnicas tomadas en el **Sistema de Reservas y Préstamo de Recursos Universitarios** (Propuesta 11.2, SC-701).

---

## 1. Separación estricta de soluciones (API vs. MVC por HTTP)
- **Decisión**: Mantener `SistemasReserva` (API) y `SistemasReservaWeb` (MVC) en dos soluciones independientes sin referencias de proyecto entre sí; `SistemasReserva.Web` consume el API exclusivamente mediante clientes tipados con `IHttpClientFactory` y un `DelegatingHandler` (`TokenJwtHandler`).
- **Alternativas evaluadas**: Unir ambos proyectos en una sola solución compartiendo `Abstracciones`, o usar Razor Pages dentro del mismo proyecto del API.
- **Justificación**: Garantiza el desacoplamiento exigido por la arquitectura obligatoria (Sección 4), impide filtraciones de lógica de negocio o entidades EF Core hacia la capa de presentación y permite desplegar ambos servicios de forma independiente.

## 2. Comunicación de Flujo hacia el API mediante jerarquía de excepciones propias
- **Decisión**: `Flujo` no referencia `Microsoft.AspNetCore.*`; ante errores de negocio o acceso lanza excepciones de dominio (`ExcepcionDominio`, `ReglaNegocioException`, `NoEncontradoException`, `ConflictoException`, `AccesoDenegadoException`, `ConfirmacionRequeridaException`) traducidas centralmente a `ProblemDetails` (`application/problem+json`) en `ManejadorExcepcionesGlobal`.
- **Alternativas evaluadas**: Retornar un objeto `Resultado<T>` en cada método de `Flujo` y mapearlo manualmente en cada controlador.
- **Justificación**: Mantiene los controladores delgados (solo reciben, delegan y responden), evita código repetitivo de mapeo de errores en 16 controladores y asegura un formato uniforme `ProblemDetails` en toda la API.

## 3. Control de concurrencia optimista y bloqueo transaccional en reservas (RG-04)
- **Decisión**: Combinar un bloqueo transaccional por recurso (`BloquearRecurso` dentro de `ITransaccionDa`) al crear reservas simultáneas con concurrencia optimista (`RowVersion` / `byte[] Version`) en la entidad `Reserva` para transiciones de estado (`Aprobar`, `Rechazar`, `Cancelar`, `Entregar`), devolviendo `409 Conflict` ante colisiones.
- **Alternativas evaluadas**: Bloqueo pesimista global de la tabla `Reservas` o confiar únicamente en `RowVersion` sin bloqueo previo al insertar.
- **Justificación**: `RowVersion` detecta modificaciones sobre una fila existente, pero no impide dos `INSERT` simultáneos que se solapen en horario; la combinación resuelve ambos escenarios sin degradar la concurrencia entre recursos distintos.

## 4. Tarea en segundo plano con alcance (Scope) por ítem (`TareaReservasAutomaticas`)
- **Decisión**: El `BackgroundService` (Singleton) crea un `AsyncScope` para listar candidatos y un `AsyncScope` independiente para procesar cada reserva o sanción (`MarcarNoShow`, `ExpirarPendiente`, `CrearSancionAutomatica`, `VencerSancion`).
- **Alternativas evaluadas**: Procesar todo el lote dentro de un único `DbContext` y una sola transacción.
- **Justificación**: `DbContext` es `Scoped` y no es seguro entre hilos; aislar cada ítem en su propio alcance evita que un conflicto de concurrencia (`409`) o error puntual en una reserva aborte o contamine el procesamiento del resto del lote.

## 5. Predicción informativa de riesgo de `NoShow` con ML.NET (`SdcaLogisticRegression`)
- **Decisión**: Entrenar un modelo binario con `Microsoft.ML` (`SdcaLogisticRegression`) usando reservas históricas `Completada` y `NoShow` con tres variables (tasa previa de ausencias del usuario, horas de anticipación y tipo de recurso), devolviendo `"Sin datos suficientes"` si no existen al menos 10 muestras con ambas clases.
- **Alternativas evaluadas**: Heurística fija basada únicamente en el porcentaje de ausencias del usuario, o bloquear automáticamente reservas con riesgo alto.
- **Justificación**: Cumple el requisito de Machine Learning real sobre los datos del dominio (HU-18), evita fuga de datos futuros al calcular la tasa previa de cada muestra cronológicamente y mantiene el resultado como indicador informativo para el aprobador sin sustituir las reglas deterministas.

## 6. Tablero ligero con Minimal API + `IRouteConstraint` + `ETag` en consultas paginadas
- **Decisión**: Exponer métricas rápidas y consultas de ocupación en `TableroEndpoints` usando Minimal API (`MapGet`/`MapPost`) y la restricción de ruta personalizada `CodigoRecursoConstraint`, mientras los listados paginados como `SancionController` utilizan `RespuestasHttp.OkPaginado` con `ETag` fuerte (SHA-256) y cabeceras `X-Total-Count`, `X-Page`, `X-Page-Size`, `X-Total-Pages`.
- **Alternativas evaluadas**: Colocar todas las rutas como controladores MVC tradicionales sin caché HTTP condicional.
- **Justificación**: Demuestra el uso idiomático de Minimal API y restricciones de ruta personalizadas sin duplicar lógica de negocio (delegan en `Flujo`), y el `ETag` con `304 Not Modified` reduce transferencia en consultas repetidas manteniendo aislamiento por token (`Vary: Authorization`).

## 7. Reporte de ocupación mediante procedimiento almacenado y CSV con BOM UTF-8
- **Decisión**: Implementar `sp_ReporteOcupacionPorPeriodo` dentro de la migración `SancionesYReportes` e invocarlo desde `ReporteDa` con `FromSqlInterpolated` sobre la entidad sin llave `OcupacionRecursoFila`, generando descargas CSV en `GeneradorCsv` con separador `;` y BOM UTF-8 (`0xEF 0xBB 0xBF`).
- **Alternativas evaluadas**: Calcular el reporte exclusivamente en memoria con LINQ o exportar CSV sin BOM y separado por comas.
- **Justificación**: Cumple con el requisito de procedimiento almacenado invocado de forma segura desde EF Core (sin concatenación SQL), y el BOM UTF-8 con `;` permite que Microsoft Excel en configuración regional en español abra tildes y columnas correctamente sin asistente de importación.
