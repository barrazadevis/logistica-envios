namespace LogisticaEnvios.Application;

/// <summary>No distingue entre usuario inexistente y contraseña errónea, para no revelar qué usuarios existen.</summary>
public sealed class CredencialesInvalidasException() : Exception("Usuario o contraseña incorrectos.");
