using System.ComponentModel.DataAnnotations;

namespace Abstracciones.Validaciones;

/// <summary>
/// Validación personalizada a nivel de clase: la propiedad de fin debe ser posterior a la de inicio.
/// Sirve para cualquier tipo comparable (DateTime, TimeOnly...). Se usa en horarios y bloqueos.
/// </summary>
[AttributeUsage(AttributeTargets.Class)]
public class FinPosteriorAInicioAttribute(string propiedadInicio, string propiedadFin) : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is null) return ValidationResult.Success;

        var tipo = value.GetType();
        var inicio = tipo.GetProperty(propiedadInicio)?.GetValue(value) as IComparable;
        var fin = tipo.GetProperty(propiedadFin)?.GetValue(value);

        if (inicio is null || fin is null || inicio.CompareTo(fin) < 0)
            return ValidationResult.Success;

        return new ValidationResult(
            ErrorMessage ?? $"{propiedadFin} debe ser posterior a {propiedadInicio}.",
            [propiedadFin]);
    }
}
