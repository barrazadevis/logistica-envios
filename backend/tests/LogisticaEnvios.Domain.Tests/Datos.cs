using LogisticaEnvios.Domain.Envios;
using LogisticaEnvios.Domain.Tarifas;

namespace LogisticaEnvios.Domain.Tests;

/// <summary>Valores del enunciado, usados como punto de partida por las pruebas.</summary>
internal static class Datos
{
    public static readonly RangoValorDeclarado[] Rangos =
    [
        new(100_000m, 1.0m),
        new(500_000m, 1.5m),
        new(750_000m, 2.5m),
        new(1_000_000m, 3.0m),
        new(1_500_000m, 4.0m)
    ];

    public static Tarifario Tarifario(
        decimal tarifaBase = 45_000m,
        decimal tope = 1_500_000m,
        decimal iva = 19m,
        IEnumerable<RangoValorDeclarado>? rangos = null) =>
        new(tarifaBase, 5m, 2_000m, tope, 1.2m, iva, rangos ?? Rangos);

    public static Paquete Paquete(
        decimal largo = 0.4m, decimal ancho = 0.3m, decimal alto = 0.2m,
        decimal peso = 4m, decimal valorDeclarado = 80_000m) =>
        new(largo, ancho, alto, peso, valorDeclarado);

    public static Persona Persona(
        string? primerNombre = "José", string? segundoNombre = null,
        string? primerApellido = "Muñoz", string? segundoApellido = null,
        string? direccion = "Calle 10 # 20-30", string? telefono = "3001234567") =>
        new(new Documento(TipoDocumento.CC, "1020304050"), primerNombre, segundoNombre,
            primerApellido, segundoApellido, new Ciudad("11001", "Bogotá D.C."), direccion, telefono);
}
