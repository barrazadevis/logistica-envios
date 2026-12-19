using LogisticaEnvios.Application.Puertos.Entrada;
using LogisticaEnvios.Application.Puertos.Salida;
using LogisticaEnvios.Domain.Envios;
using LogisticaEnvios.Domain.Excepciones;
using LogisticaEnvios.Domain.Tarifas;

namespace LogisticaEnvios.Application.CasosDeUso;

internal sealed class RegistrarEnvio(
    ITarifarioRepository tarifarios,
    ICiudadRepository ciudades,
    IEnvioRepository envios,
    IConsecutivoRemesa consecutivo,
    IUnidadDeTrabajo unidadDeTrabajo,
    TimeProvider reloj) : IRegistrarEnvio
{
    public async Task<Envio> EjecutarAsync(RegistrarEnvioCommand comando, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(comando);

        // Lecturas y validaciones de datos van antes de la transacción: el consecutivo
        // bloquea a las demás ventas y conviene retenerlo lo mínimo.
        var paquete = new Paquete(comando.Paquete.LargoM, comando.Paquete.AnchoM, comando.Paquete.AltoM,
            comando.Paquete.PesoKg, comando.Paquete.ValorDeclarado);
        var remitente = await CrearPersonaAsync(comando.Remitente, nameof(comando.Remitente), ct);
        var destinatario = await CrearPersonaAsync(comando.Destinatario, nameof(comando.Destinatario), ct);
        var tarifario = await tarifarios.ObtenerVigenteAsync(ct);

        return await unidadDeTrabajo.EjecutarEnTransaccionAsync(async token =>
        {
            var numero = await consecutivo.SiguienteAsync(token);
            var envio = Envio.Registrar(numero, reloj.GetUtcNow(), remitente, destinatario, paquete, tarifario);
            await envios.AgregarAsync(envio, token);
            return envio;
        }, ct);
    }

    private async Task<Persona> CrearPersonaAsync(DatosPersona datos, string seccion, CancellationToken ct)
    {
        var ciudad = await ciudades.ObtenerAsync(datos.CodigoCiudad, ct)
            ?? throw new DatoInvalidoException($"{seccion}.{nameof(datos.CodigoCiudad)}", "La ciudad no existe en el catálogo.");

        return new Persona(new Documento(datos.TipoDocumento, datos.NumeroDocumento),
            datos.PrimerNombre, datos.SegundoNombre, datos.PrimerApellido, datos.SegundoApellido,
            ciudad, datos.Direccion, datos.Telefono);
    }
}
