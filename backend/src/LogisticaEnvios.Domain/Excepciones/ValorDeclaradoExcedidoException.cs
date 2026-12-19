namespace LogisticaEnvios.Domain.Excepciones;

public sealed class ValorDeclaradoExcedidoException(decimal valorDeclarado, decimal tope)
    : DomainException(
        "VALOR_DECLARADO_EXCEDIDO",
        $"El valor declarado ({valorDeclarado}) supera el tope permitido ({tope}).")
{
    public decimal ValorDeclarado { get; } = valorDeclarado;
    public decimal Tope { get; } = tope;
}
