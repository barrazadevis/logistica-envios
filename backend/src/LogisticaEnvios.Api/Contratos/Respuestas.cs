using LogisticaEnvios.Application.Puertos.Entrada;
using LogisticaEnvios.Domain.Envios;
using LogisticaEnvios.Domain.Tarifas;

namespace LogisticaEnvios.Api.Contratos;

public sealed record LoginResponse(string Token, DateTimeOffset ExpiraEn, UsuarioResponse Usuario)
{
    public static LoginResponse Desde(SesionIniciada s) =>
        new(s.Token, s.ExpiraEn, new UsuarioResponse(s.NombreUsuario, s.NombreCompleto, s.Rol));
}

public sealed record UsuarioResponse(string NombreUsuario, string NombreCompleto, string Rol);

public sealed record CiudadResponse(string Codigo, string Nombre)
{
    public static CiudadResponse Desde(Ciudad c) => new(c.Codigo, c.Nombre);
}

/// <summary>Parámetros vigentes. Los porcentajes van en puntos: 19 equivale a 19 %.</summary>
public sealed record TarifarioResponse(
    decimal TarifaBase,
    decimal PesoBaseKg,
    decimal ValorKgAdicional,
    decimal TopeValorDeclarado,
    decimal LimiteVolumenM3,
    decimal PorcentajeIva,
    IReadOnlyList<RangoResponse> Rangos)
{
    public static TarifarioResponse Desde(Tarifario t) => new(t.TarifaBase, t.PesoBaseKg, t.ValorKgAdicional,
        t.TopeValorDeclarado, t.LimiteVolumenM3, t.PorcentajeIva,
        [.. t.Rangos.Select(r => new RangoResponse(r.Hasta, r.Porcentaje))]);
}

/// <param name="Hasta">Límite superior, incluido. El rango empieza donde termina el anterior.</param>
public sealed record RangoResponse(decimal Hasta, decimal Porcentaje);

public sealed record PersonaResponse(
    TipoDocumento TipoDocumento,
    string NumeroDocumento,
    string NombreCompleto,
    CiudadResponse Ciudad,
    string Direccion,
    string Telefono)
{
    public static PersonaResponse Desde(Persona p) => new(p.Documento.Tipo, p.Documento.Numero,
        p.NombreCompleto, CiudadResponse.Desde(p.Ciudad), p.Direccion, p.Telefono);
}

public sealed record PaqueteResponse(
    decimal LargoM, decimal AnchoM, decimal AltoM, decimal VolumenM3, decimal PesoKg, decimal ValorDeclarado)
{
    public static PaqueteResponse Desde(Paquete p) =>
        new(p.LargoM, p.AnchoM, p.AltoM, p.VolumenM3, p.PesoKg, p.ValorDeclarado);
}

public sealed record LiquidacionResponse(
    decimal ValorBruto,
    decimal PorcentajeRecargo,
    decimal CargoValorDeclarado,
    decimal Subtotal,
    decimal PorcentajeIva,
    decimal Iva,
    decimal Total)
{
    public static LiquidacionResponse Desde(Liquidacion l) => new(l.ValorBruto, l.PorcentajeRecargo,
        l.CargoValorDeclarado, l.Subtotal, l.PorcentajeIva, l.Iva, l.Total);
}

public sealed record EnvioResponse(
    long NumeroRemesa,
    DateTimeOffset FechaVenta,
    PersonaResponse Remitente,
    PersonaResponse Destinatario,
    PaqueteResponse Paquete,
    LiquidacionResponse Liquidacion)
{
    public static EnvioResponse Desde(Envio e) => new(e.NumeroRemesa, e.FechaVenta,
        PersonaResponse.Desde(e.Remitente), PersonaResponse.Desde(e.Destinatario),
        PaqueteResponse.Desde(e.Paquete), LiquidacionResponse.Desde(e.Liquidacion));
}

/// <param name="Titular">Siempre el remitente del envío.</param>
public sealed record FacturaResponse(
    long NumeroRemesa, DateTimeOffset FechaVenta, PersonaResponse Titular, LiquidacionResponse Liquidacion)
{
    public static FacturaResponse Desde(Envio e) => new(e.NumeroRemesa, e.FechaVenta,
        PersonaResponse.Desde(e.TitularFactura), LiquidacionResponse.Desde(e.Liquidacion));
}

public sealed record PaginaResponse<T>(IReadOnlyList<T> Elementos, int Total, int Pagina, int Tamano);
