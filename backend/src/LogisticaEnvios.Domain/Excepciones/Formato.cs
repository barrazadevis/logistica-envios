using System.Globalization;

namespace LogisticaEnvios.Domain.Excepciones;

/// <summary>Formato colombiano fijo, para que los mensajes no dependan del idioma del servidor.</summary>
internal static class Formato
{
    private static readonly CultureInfo Colombia = CultureInfo.GetCultureInfo("es-CO");

    public static string Numero(decimal valor) => valor.ToString("#,0.############", Colombia);
}
