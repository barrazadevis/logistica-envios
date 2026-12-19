using LogisticaEnvios.Domain.Envios;

namespace LogisticaEnvios.Infrastructure.Persistencia.Entidades;

// Modelo de tablas, separado del dominio para que este no conozca EF Core.

internal sealed class ParametroEntity
{
    public required string Codigo { get; init; }
    public required decimal Valor { get; set; }
    public required string Descripcion { get; init; }
}

internal sealed class RangoEntity
{
    /// <summary>Clave estable: permite editar el límite sin que el seeding crea que falta el rango.</summary>
    public required string Codigo { get; init; }
    public required decimal Hasta { get; set; }
    public required decimal Porcentaje { get; set; }
}

internal sealed class CiudadEntity
{
    public required string Codigo { get; init; }
    public required string Nombre { get; init; }
    public required string Departamento { get; init; }
}

internal sealed class UsuarioEntity
{
    public int Id { get; init; }
    public required string NombreUsuario { get; init; }
    public required string NombreCompleto { get; init; }
    public required string Rol { get; init; }
    public string ContrasenaHash { get; set; } = string.Empty;
}

internal sealed class ConsecutivoEntity
{
    public required string Codigo { get; init; }
    public required long UltimoValor { get; set; }
}

internal sealed class EnvioEntity
{
    public required long NumeroRemesa { get; init; }
    public required DateTimeOffset FechaVenta { get; init; }
    public PersonaEntity Remitente { get; init; } = null!;
    public PersonaEntity Destinatario { get; init; } = null!;
    public required decimal LargoM { get; init; }
    public required decimal AnchoM { get; init; }
    public required decimal AltoM { get; init; }
    public required decimal PesoKg { get; init; }
    public required decimal ValorDeclarado { get; init; }
    public required decimal ValorBruto { get; init; }
    public required decimal PorcentajeRecargo { get; init; }
    public required decimal CargoValorDeclarado { get; init; }
    public required decimal PorcentajeIva { get; init; }
    public required decimal Iva { get; init; }

    /// <summary>Redundante a propósito: facilita auditar la tabla con SQL.</summary>
    public required decimal Total { get; init; }
}

internal sealed class PersonaEntity
{
    public required TipoDocumento TipoDocumento { get; init; }
    public required string NumeroDocumento { get; init; }
    public required string PrimerNombre { get; init; }
    public string? SegundoNombre { get; init; }
    public required string PrimerApellido { get; init; }
    public string? SegundoApellido { get; init; }
    public required string CiudadCodigo { get; init; }

    /// <summary>Copia del nombre en la fecha de venta, para reimprimir el documento original.</summary>
    public required string CiudadNombre { get; init; }
    public required string Direccion { get; init; }
    public required string Telefono { get; init; }
}
