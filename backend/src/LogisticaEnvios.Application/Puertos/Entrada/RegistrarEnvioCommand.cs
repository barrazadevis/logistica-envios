using LogisticaEnvios.Domain.Envios;

namespace LogisticaEnvios.Application.Puertos.Entrada;

/// <summary>Datos de la venta. No incluye importes: los calcula el dominio.</summary>
public sealed record RegistrarEnvioCommand(DatosPersona Remitente, DatosPersona Destinatario, DatosPaquete Paquete);

public sealed record DatosPersona(
    TipoDocumento TipoDocumento,
    string NumeroDocumento,
    string PrimerNombre,
    string? SegundoNombre,
    string PrimerApellido,
    string? SegundoApellido,
    string CodigoCiudad,
    string Direccion,
    string Telefono);

public sealed record DatosPaquete(
    decimal LargoM,
    decimal AnchoM,
    decimal AltoM,
    decimal PesoKg,
    decimal ValorDeclarado);
