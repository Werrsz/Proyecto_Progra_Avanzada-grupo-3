namespace SistemasReserva.Pruebas.Apoyo;

/// <summary>Reloj de prueba: fija "ahora" (y usa UTC como hora local) para que las reglas con tiempo no dependan del día en que se corre la prueba.</summary>
public sealed class RelojDePrueba(DateTimeOffset ahora) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => ahora;

    public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;
}
