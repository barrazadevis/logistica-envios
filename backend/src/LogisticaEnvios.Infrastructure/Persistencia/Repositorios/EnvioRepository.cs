using LogisticaEnvios.Application;
using LogisticaEnvios.Application.Puertos.Salida;
using LogisticaEnvios.Domain.Envios;
using LogisticaEnvios.Domain.Tarifas;
using LogisticaEnvios.Infrastructure.Persistencia.Entidades;
using Microsoft.EntityFrameworkCore;

namespace LogisticaEnvios.Infrastructure.Persistencia.Repositorios;

internal sealed class EnvioRepository(LogisticaDbContext db) : IEnvioRepository
{
    public async Task AgregarAsync(Envio envio, CancellationToken ct)
    {
        db.Envios.Add(AEntidad(envio));
        await db.SaveChangesAsync(ct);
    }

    public async Task<Envio?> ObtenerAsync(long numeroRemesa, CancellationToken ct)
    {
        var entidad = await db.Envios.AsNoTracking().FirstOrDefaultAsync(e => e.NumeroRemesa == numeroRemesa, ct);
        return entidad is null ? null : ADominio(entidad);
    }

    public async Task<Pagina<Envio>> ListarAsync(int pagina, int tamano, CancellationToken ct)
    {
        var total = await db.Envios.CountAsync(ct);
        var entidades = await db.Envios.AsNoTracking()
            .OrderByDescending(e => e.NumeroRemesa)
            .Skip((pagina - 1) * tamano)
            .Take(tamano)
            .ToListAsync(ct);

        return new Pagina<Envio>(entidades.ConvertAll(ADominio), total);
    }

    private static EnvioEntity AEntidad(Envio e) => new()
    {
        NumeroRemesa = e.NumeroRemesa,
        FechaVenta = e.FechaVenta,
        Remitente = AEntidad(e.Remitente),
        Destinatario = AEntidad(e.Destinatario),
        LargoM = e.Paquete.LargoM,
        AnchoM = e.Paquete.AnchoM,
        AltoM = e.Paquete.AltoM,
        PesoKg = e.Paquete.PesoKg,
        ValorDeclarado = e.Paquete.ValorDeclarado,
        ValorBruto = e.Liquidacion.ValorBruto,
        PorcentajeRecargo = e.Liquidacion.PorcentajeRecargo,
        CargoValorDeclarado = e.Liquidacion.CargoValorDeclarado,
        PorcentajeIva = e.Liquidacion.PorcentajeIva,
        Iva = e.Liquidacion.Iva,
        Total = e.Liquidacion.Total
    };

    private static PersonaEntity AEntidad(Persona p) => new()
    {
        TipoDocumento = p.Documento.Tipo,
        NumeroDocumento = p.Documento.Numero,
        PrimerNombre = p.PrimerNombre,
        SegundoNombre = p.SegundoNombre,
        PrimerApellido = p.PrimerApellido,
        SegundoApellido = p.SegundoApellido,
        CiudadCodigo = p.Ciudad.Codigo,
        CiudadNombre = p.Ciudad.Nombre,
        Direccion = p.Direccion,
        Telefono = p.Telefono
    };

    private static Envio ADominio(EnvioEntity e) => Envio.Reconstituir(
        e.NumeroRemesa,
        e.FechaVenta,
        ADominio(e.Remitente),
        ADominio(e.Destinatario),
        new Paquete(e.LargoM, e.AnchoM, e.AltoM, e.PesoKg, e.ValorDeclarado),
        new Liquidacion(e.ValorBruto, e.PorcentajeRecargo, e.CargoValorDeclarado, e.PorcentajeIva, e.Iva));

    private static Persona ADominio(PersonaEntity p) => new(
        new Documento(p.TipoDocumento, p.NumeroDocumento),
        p.PrimerNombre, p.SegundoNombre, p.PrimerApellido, p.SegundoApellido,
        new Ciudad(p.CiudadCodigo, p.CiudadNombre), p.Direccion, p.Telefono);
}
