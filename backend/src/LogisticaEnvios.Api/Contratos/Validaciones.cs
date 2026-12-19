using System.ComponentModel.DataAnnotations;
using LogisticaEnvios.Domain.Tarifas;

namespace LogisticaEnvios.Api.Contratos;

/// <summary>Medida positiva con un máximo de decimales.</summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class MedidaAttribute(int decimales) : ValidationAttribute
{
    public override bool IsValid(object? value) =>
        value is null
        || value is decimal d && d > 0 && d <= Paquete.MedidaMaxima && decimal.Round(d, decimales) == d;

    public override string FormatErrorMessage(string name) =>
        $"Debe ser mayor a cero, máximo {Paquete.MedidaMaxima} y con hasta {decimales} decimales.";
}

/// <summary>Valor positivo en pesos, sin decimales. El tope es una regla de negocio y lo aplica el dominio.</summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class PesosEnterosAttribute : ValidationAttribute
{
    public override bool IsValid(object? value) =>
        value is null || value is decimal d && d > 0 && decimal.Truncate(d) == d;

    public override string FormatErrorMessage(string name) => "Debe ser un valor en pesos enteros mayor a cero.";
}
