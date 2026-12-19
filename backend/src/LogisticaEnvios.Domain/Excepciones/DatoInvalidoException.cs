namespace LogisticaEnvios.Domain.Excepciones;

public sealed class DatoInvalidoException(string campo, string mensaje)
    : DomainException("DATO_INVALIDO", mensaje)
{
    public string Campo { get; } = campo;
}
