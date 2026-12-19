namespace LogisticaEnvios.Domain.Excepciones;

public sealed class ValorDeclaradoExcedidoException(decimal valorDeclarado, decimal tope)
    : DomainException(
        "VALOR_DECLARADO_EXCEDIDO",
        $"El valor declarado (${Formato.Numero(valorDeclarado)}) supera el tope permitido (${Formato.Numero(tope)}).")
{
    public decimal ValorDeclarado { get; } = valorDeclarado;
    public decimal Tope { get; } = tope;
}
