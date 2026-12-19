namespace LogisticaEnvios.Domain.Excepciones;

/// <summary>Incumplimiento de una regla de negocio. El código es estable y apto para el cliente.</summary>
public abstract class DomainException(string codigo, string mensaje) : Exception(mensaje)
{
    public string Codigo { get; } = codigo;
}
