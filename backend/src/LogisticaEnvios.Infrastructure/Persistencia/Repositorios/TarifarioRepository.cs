using LogisticaEnvios.Application.Puertos.Salida;
using LogisticaEnvios.Domain.Excepciones;
using LogisticaEnvios.Domain.Tarifas;
using Microsoft.EntityFrameworkCore;

namespace LogisticaEnvios.Infrastructure.Persistencia.Repositorios;

internal sealed class TarifarioRepository(LogisticaDbContext db) : ITarifarioRepository
{
    // Sin caché a propósito: un cambio en la base de datos aplica desde la siguiente petición.
    public async Task<Tarifario> ObtenerVigenteAsync(CancellationToken ct)
    {
        var parametros = await db.Parametros.AsNoTracking().ToDictionaryAsync(p => p.Codigo, p => p.Valor, ct);
        var rangos = await db.Rangos.AsNoTracking()
            .Select(r => new RangoValorDeclarado(r.Hasta, r.Porcentaje))
            .ToListAsync(ct);

        return new Tarifario(
            Valor(Codigos.TarifaBase),
            Valor(Codigos.PesoBaseKg),
            Valor(Codigos.ValorKgAdicional),
            Valor(Codigos.TopeValorDeclarado),
            Valor(Codigos.LimiteVolumenM3),
            Valor(Codigos.PorcentajeIva),
            rangos);

        decimal Valor(string codigo) => parametros.TryGetValue(codigo, out var valor)
            ? valor
            : throw new ParametrizacionInvalidaException($"Falta el parámetro {codigo}.");
    }
}
