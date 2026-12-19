namespace LogisticaEnvios.Domain.Excepciones;

public sealed class VolumenExcedidoException(decimal volumenM3, decimal limiteM3)
    : DomainException(
        "VOLUMEN_EXCEDIDO",
        $"El volumen del paquete ({Formato.Numero(volumenM3)} m³) supera el límite permitido ({Formato.Numero(limiteM3)} m³).")
{
    public decimal VolumenM3 { get; } = volumenM3;
    public decimal LimiteM3 { get; } = limiteM3;
}
