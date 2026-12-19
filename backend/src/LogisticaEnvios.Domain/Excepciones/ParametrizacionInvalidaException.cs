namespace LogisticaEnvios.Domain.Excepciones;

/// <summary>
/// Los parámetros almacenados son incoherentes. No hereda de <see cref="DomainException"/>
/// porque es un fallo de configuración del servidor (500), no un error del cliente (422).
/// </summary>
public sealed class ParametrizacionInvalidaException(string mensaje) : Exception(mensaje);
