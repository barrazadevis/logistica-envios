namespace LogisticaEnvios.Application;

public sealed record Pagina<T>(IReadOnlyList<T> Elementos, int Total);
