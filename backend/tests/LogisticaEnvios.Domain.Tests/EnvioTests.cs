using LogisticaEnvios.Domain.Envios;
using LogisticaEnvios.Domain.Excepciones;

namespace LogisticaEnvios.Domain.Tests;

public class EnvioTests
{
    private static readonly DateTimeOffset Fecha = new(2026, 1, 15, 10, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Registrar_LiquidaYFacturaAlRemitente()
    {
        var remitente = Datos.Persona(primerNombre: "Ana");
        var destinatario = Datos.Persona(primerNombre: "Luis");

        var envio = Envio.Registrar(1_000_001, Fecha, remitente, destinatario, Datos.Paquete(), Datos.Tarifario());

        Assert.Equal(1_000_001, envio.NumeroRemesa);
        Assert.Equal(54_085.50m, envio.Liquidacion.Total);
        Assert.Same(remitente, envio.TitularFactura);
    }

    [Fact]
    public void Registrar_ConPaqueteFueraDeLimites_NoCreaElEnvio() =>
        Assert.Throws<VolumenExcedidoException>(() => Envio.Registrar(
            1_000_001, Fecha, Datos.Persona(), Datos.Persona(),
            Datos.Paquete(1.5m, 1m, 0.9m), Datos.Tarifario()));

    [Fact]
    public void Dominio_SoloDependeDeLaBibliotecaBase() =>
        Assert.All(typeof(Envio).Assembly.GetReferencedAssemblies(),
            a => Assert.StartsWith("System.", a.Name));
}
