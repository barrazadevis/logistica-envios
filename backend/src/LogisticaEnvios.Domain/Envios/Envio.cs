using LogisticaEnvios.Domain.Excepciones;
using LogisticaEnvios.Domain.Tarifas;

namespace LogisticaEnvios.Domain.Envios;

/// <summary>Venta de un envío. Solo se crea liquidándola con el tarifario vigente.</summary>
public sealed class Envio
{
    public long NumeroRemesa { get; }
    public DateTimeOffset FechaVenta { get; }
    public Persona Remitente { get; }
    public Persona Destinatario { get; }
    public Paquete Paquete { get; }
    public Liquidacion Liquidacion { get; }

    /// <summary>La factura se emite siempre a nombre del remitente.</summary>
    public Persona TitularFactura => Remitente;

    private Envio(long numeroRemesa, DateTimeOffset fechaVenta, Persona remitente,
        Persona destinatario, Paquete paquete, Liquidacion liquidacion)
    {
        NumeroRemesa = numeroRemesa;
        FechaVenta = fechaVenta;
        Remitente = remitente;
        Destinatario = destinatario;
        Paquete = paquete;
        Liquidacion = liquidacion;
    }

    /// <summary>
    /// Registra una venta. No recibe importes: los calcula, para no confiar en los del cliente.
    /// </summary>
    public static Envio Registrar(long numeroRemesa, DateTimeOffset fechaVenta, Persona remitente,
        Persona destinatario, Paquete paquete, Tarifario tarifario)
    {
        ArgumentNullException.ThrowIfNull(remitente);
        ArgumentNullException.ThrowIfNull(destinatario);
        ArgumentNullException.ThrowIfNull(tarifario);

        if (numeroRemesa <= 0)
            throw new DatoInvalidoException(nameof(NumeroRemesa), "El número de remesa debe ser positivo.");

        return new Envio(numeroRemesa, fechaVenta, remitente, destinatario, paquete, tarifario.Liquidar(paquete));
    }

    /// <summary>
    /// Reconstruye una venta ya registrada con la liquidación que se le aplicó en su momento.
    /// Uso exclusivo de los adaptadores de persistencia.
    /// </summary>
    public static Envio Reconstituir(long numeroRemesa, DateTimeOffset fechaVenta, Persona remitente,
        Persona destinatario, Paquete paquete, Liquidacion liquidacion) =>
        new(numeroRemesa, fechaVenta, remitente, destinatario, paquete, liquidacion);
}
