using System.Globalization;
using System.Text;

namespace Flujo.Reportes;

/// <summary>
/// Arma archivos CSV para Excel: UTF-8 con BOM (HU-17.4), CRLF, valores con comas, comillas o saltos de línea entre comillas,
/// y protección contra inyección de fórmulas. Es una función pura, así que se prueba sin base de datos.
/// </summary>
public static class GeneradorCsv
{
    private static readonly UTF8Encoding Utf8ConBom = new(encoderShouldEmitUTF8Identifier: true);

    // Excel en español usa la coma como separador decimal; con ";" como separador de columnas los números deben llevar coma.
    private static readonly NumberFormatInfo DecimalConComa = new() { NumberDecimalSeparator = "," };

    /// <summary>Devuelve el BOM seguido del contenido. Sin filas, el archivo trae solo los encabezados (HU-17.3).</summary>
    public static byte[] Generar(char separador, IReadOnlyList<string> encabezados, IEnumerable<IReadOnlyList<object?>> filas)
    {
        var formato = separador == ',' ? CultureInfo.InvariantCulture.NumberFormat : DecimalConComa;
        var texto = new StringBuilder();

        AgregarFila(texto, separador, encabezados.Select(e => Celda(e, separador, formato)));
        foreach (var fila in filas)
            AgregarFila(texto, separador, fila.Select(v => Celda(v, separador, formato)));

        return [.. Utf8ConBom.GetPreamble(), .. Utf8ConBom.GetBytes(texto.ToString())];
    }

    private static void AgregarFila(StringBuilder texto, char separador, IEnumerable<string> celdas) =>
        texto.AppendJoin(separador, celdas).Append("\r\n");

    private static string Celda(object? valor, char separador, NumberFormatInfo formato)
    {
        var texto = valor switch
        {
            null => string.Empty,
            bool b => b ? "Sí" : "No",
            decimal d => d.ToString("0.##", formato),
            double d => d.ToString("0.##", formato),
            float f => f.ToString("0.##", formato),
            IFormattable f => f.ToString(null, formato),
            _ => valor.ToString() ?? string.Empty
        };

        // Un texto que empieza con = + - @ se interpretaría como fórmula al abrirlo en Excel: se antepone un apóstrofo.
        if (valor is string && texto.Length > 0 && texto[0] is '=' or '+' or '-' or '@' or '\t' or '\r')
            texto = "'" + texto;

        var requiereComillas = texto.Contains(separador) || texto.Contains('"') || texto.Contains('\n') || texto.Contains('\r');
        return requiereComillas ? $"\"{texto.Replace("\"", "\"\"")}\"" : texto;
    }
}
