namespace LogisticaEnvios.Domain.Tarifas;

/// <summary>
/// Resultado de liquidar un paquete. Conserva los porcentajes aplicados para poder
/// reimprimir la factura aunque el tarifario cambie después.
/// </summary>
public sealed record Liquidacion(
    decimal ValorBruto,
    decimal PorcentajeRecargo,
    decimal CargoValorDeclarado,
    decimal PorcentajeIva,
    decimal Iva)
{
    public decimal Subtotal => ValorBruto + CargoValorDeclarado;
    public decimal Total => Subtotal + Iva;
}
