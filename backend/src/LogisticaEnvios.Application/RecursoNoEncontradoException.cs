namespace LogisticaEnvios.Application;

public sealed class RecursoNoEncontradoException(string mensaje) : Exception(mensaje);
