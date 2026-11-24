using System.Text.Json;
using System.Text.Json.Serialization;

namespace SistemasReserva.Web.Models.Api;

public static class ApiJson
{
    public static readonly JsonSerializerOptions Opciones = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };
}
