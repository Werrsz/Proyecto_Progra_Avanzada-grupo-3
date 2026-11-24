using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace SistemasReserva.API.Documentacion;

/// <summary>Declara el esquema Bearer en el documento OpenAPI para poder enviar el JWT desde Scalar.</summary>
public class EsquemaBearerTransformer : IOpenApiDocumentTransformer
{
    public const string Esquema = "Bearer";

    public Task TransformAsync(OpenApiDocument document, OpenApiDocumentTransformerContext context, CancellationToken cancellationToken)
    {
        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
        document.Components.SecuritySchemes[Esquema] = new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            Description = "Token obtenido en POST /api/autenticacion/login"
        };

        document.Security ??= [];
        document.Security.Add(new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference(Esquema, document)] = []
        });
        return Task.CompletedTask;
    }
}
