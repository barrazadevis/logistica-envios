using LogisticaEnvios.Domain.Envios;
using LogisticaEnvios.Domain.Excepciones;

namespace LogisticaEnvios.Domain.Tests;

public class ValidacionDatosTests
{
    [Theory]
    [InlineData(TipoDocumento.CC, "1020304050")]
    [InlineData(TipoDocumento.CE, "123456")]
    [InlineData(TipoDocumento.NIT, "900123456")]
    [InlineData(TipoDocumento.NIT, "900123456-7")]
    [InlineData(TipoDocumento.Pasaporte, "AB123456")]
    public void Documento_Valido(TipoDocumento tipo, string numero) =>
        Assert.Equal(numero, new Documento(tipo, numero).Numero);

    [Theory]
    [InlineData(TipoDocumento.CC, null)]
    [InlineData(TipoDocumento.CC, "12A45678")]
    [InlineData(TipoDocumento.CC, "12345678901")]
    [InlineData(TipoDocumento.CE, "ABC123")]
    [InlineData(TipoDocumento.NIT, "12345")]
    [InlineData(TipoDocumento.Pasaporte, "AB-1234")]
    [InlineData((TipoDocumento)99, "123456")]
    public void Documento_Invalido(TipoDocumento tipo, string? numero) =>
        Assert.Throws<DatoInvalidoException>(() => new Documento(tipo, numero));

    [Theory]
    [InlineData("José")]
    [InlineData("Begoña")]
    [InlineData("De la Hoz")]
    public void Nombre_Valido(string nombre) =>
        Assert.Equal(nombre, Datos.Persona(primerNombre: nombre).PrimerNombre);

    [Theory]
    [InlineData(null)]
    [InlineData("  ")]
    [InlineData("Ana1")]
    [InlineData("Ana!")]
    public void PrimerNombre_Invalido(string? nombre) =>
        Assert.Equal("PrimerNombre",
            Assert.Throws<DatoInvalidoException>(() => Datos.Persona(primerNombre: nombre)).Campo);

    [Fact]
    public void Nombre_ConTildeDescompuesta_SeNormaliza() =>
        Assert.Equal("Jos\u00e9", Datos.Persona(primerNombre: "Jose\u0301").PrimerNombre);

    [Fact]
    public void Opcionales_Vacios_SeOmitenDelNombreCompleto() =>
        Assert.Equal("José Muñoz", Datos.Persona(segundoNombre: "", segundoApellido: " ").NombreCompleto);

    [Fact]
    public void SegundoNombre_ConNumeros_EsInvalido() =>
        Assert.Throws<DatoInvalidoException>(() => Datos.Persona(segundoNombre: "Luis2"));

    [Theory]
    [InlineData(null)]
    [InlineData("300 123 4567")]
    [InlineData("300123456a")]
    [InlineData("3001234567\n")]
    public void Telefono_Invalido(string? telefono) =>
        Assert.Throws<DatoInvalidoException>(() => Datos.Persona(telefono: telefono));

    [Theory]
    [InlineData(null)]
    [InlineData("#-")]
    [InlineData("Calle 10 <script>")]
    public void Direccion_Invalida(string? direccion) =>
        Assert.Throws<DatoInvalidoException>(() => Datos.Persona(direccion: direccion));

    [Fact]
    public void Paquete_ConMedidasNoPositivasOValorConDecimales_EsInvalido()
    {
        Assert.Throws<DatoInvalidoException>(() => Datos.Paquete(largo: 0m));
        Assert.Throws<DatoInvalidoException>(() => Datos.Paquete(ancho: -1m));
        Assert.Throws<DatoInvalidoException>(() => Datos.Paquete(alto: 0m));
        Assert.Throws<DatoInvalidoException>(() => Datos.Paquete(peso: 0m));
        Assert.Throws<DatoInvalidoException>(() => Datos.Paquete(valorDeclarado: 0m));
        Assert.Throws<DatoInvalidoException>(() => Datos.Paquete(valorDeclarado: 100.5m));
    }

    [Fact]
    public void Paquete_ConMasPrecisionOTamanoDelAdmitido_EsInvalido()
    {
        Assert.Throws<DatoInvalidoException>(() => Datos.Paquete(largo: 0.12345m));
        Assert.Throws<DatoInvalidoException>(() => Datos.Paquete(peso: 1.2345m));
        Assert.Throws<DatoInvalidoException>(() => Datos.Paquete(alto: decimal.MaxValue));
    }
}
