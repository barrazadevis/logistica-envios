namespace LogisticaEnvios.Domain.Tarifas;

/// <summary>
/// Rango definido solo por su límite superior (incluido). El inferior es el tope del rango
/// anterior, de modo que no puede haber huecos ni solapamientos.
/// </summary>
/// <param name="Porcentaje">En puntos porcentuales: 1.5 equivale a 1,5 %.</param>
public sealed record RangoValorDeclarado(decimal Hasta, decimal Porcentaje);
