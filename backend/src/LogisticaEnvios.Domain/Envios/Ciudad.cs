using LogisticaEnvios.Domain.Excepciones;

namespace LogisticaEnvios.Domain.Envios;

public sealed record Ciudad
{
    /// <summary>Código DANE del municipio.</summary>
    public string Codigo { get; }
    public string Nombre { get; }

    public Ciudad(string? codigo, string? nombre)
    {
        if (string.IsNullOrWhiteSpace(codigo) || string.IsNullOrWhiteSpace(nombre))
            throw new DatoInvalidoException(nameof(Ciudad), "La ciudad es obligatoria.");

        Codigo = codigo.Trim();
        Nombre = nombre.Trim();
    }
}
