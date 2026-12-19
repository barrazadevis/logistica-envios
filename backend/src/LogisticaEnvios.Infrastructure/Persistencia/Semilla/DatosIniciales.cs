using LogisticaEnvios.Infrastructure.Persistencia.Entidades;

namespace LogisticaEnvios.Infrastructure.Persistencia.Semilla;

/// <summary>Valores de la primera instalación. Después manda lo que haya en la base de datos.</summary>
internal static class DatosIniciales
{
    public const string ContrasenaUsuarioPrueba = "Operador2026*";

    public static UsuarioEntity UsuarioPrueba() => new()
    {
        NombreUsuario = "operador",
        NombreCompleto = "Operador Logístico",
        Rol = "Operador"
    };

    /// <summary>La primera venta toma el siguiente: 1000001.</summary>
    public static ConsecutivoEntity[] Consecutivos() =>
        [new() { Codigo = Codigos.ConsecutivoRemesa, UltimoValor = 1_000_000 }];

    public static ParametroEntity[] Parametros() =>
    [
        new() { Codigo = Codigos.TarifaBase, Valor = 45_000m, Descripcion = "Tarifa base en COP" },
        new() { Codigo = Codigos.PesoBaseKg, Valor = 5m, Descripcion = "Peso en kg cubierto por la tarifa base" },
        new() { Codigo = Codigos.ValorKgAdicional, Valor = 2_000m, Descripcion = "Valor en COP por kg adicional" },
        new() { Codigo = Codigos.TopeValorDeclarado, Valor = 1_500_000m, Descripcion = "Valor declarado máximo en COP. El último rango debe cubrirlo" },
        new() { Codigo = Codigos.LimiteVolumenM3, Valor = 1.2m, Descripcion = "Volumen máximo en m³" },
        new() { Codigo = Codigos.PorcentajeIva, Valor = 19m, Descripcion = "IVA en puntos porcentuales (19 = 19 %)" }
    ];

    public static RangoEntity[] Rangos() =>
    [
        new() { Codigo = "RANGO_1", Hasta = 100_000m, Porcentaje = 1.0m },
        new() { Codigo = "RANGO_2", Hasta = 500_000m, Porcentaje = 1.5m },
        new() { Codigo = "RANGO_3", Hasta = 750_000m, Porcentaje = 2.5m },
        new() { Codigo = "RANGO_4", Hasta = 1_000_000m, Porcentaje = 3.0m },
        new() { Codigo = "RANGO_5", Hasta = 1_500_000m, Porcentaje = 4.0m }
    ];

    /// <summary>Capitales de los 32 departamentos con su código DANE. Bogotá lo es de Cundinamarca.</summary>
    public static CiudadEntity[] Ciudades() =>
    [
        C("05001", "Medellín", "Antioquia"),
        C("08001", "Barranquilla", "Atlántico"),
        C("11001", "Bogotá D.C.", "Cundinamarca"),
        C("13001", "Cartagena de Indias", "Bolívar"),
        C("15001", "Tunja", "Boyacá"),
        C("17001", "Manizales", "Caldas"),
        C("18001", "Florencia", "Caquetá"),
        C("19001", "Popayán", "Cauca"),
        C("20001", "Valledupar", "Cesar"),
        C("23001", "Montería", "Córdoba"),
        C("27001", "Quibdó", "Chocó"),
        C("41001", "Neiva", "Huila"),
        C("44001", "Riohacha", "La Guajira"),
        C("47001", "Santa Marta", "Magdalena"),
        C("50001", "Villavicencio", "Meta"),
        C("52001", "Pasto", "Nariño"),
        C("54001", "Cúcuta", "Norte de Santander"),
        C("63001", "Armenia", "Quindío"),
        C("66001", "Pereira", "Risaralda"),
        C("68001", "Bucaramanga", "Santander"),
        C("70001", "Sincelejo", "Sucre"),
        C("73001", "Ibagué", "Tolima"),
        C("76001", "Cali", "Valle del Cauca"),
        C("81001", "Arauca", "Arauca"),
        C("85001", "Yopal", "Casanare"),
        C("86001", "Mocoa", "Putumayo"),
        C("88001", "San Andrés", "San Andrés, Providencia y Santa Catalina"),
        C("91001", "Leticia", "Amazonas"),
        C("94001", "Inírida", "Guainía"),
        C("95001", "San José del Guaviare", "Guaviare"),
        C("97001", "Mitú", "Vaupés"),
        C("99001", "Puerto Carreño", "Vichada")
    ];

    private static CiudadEntity C(string codigo, string nombre, string departamento) =>
        new() { Codigo = codigo, Nombre = nombre, Departamento = departamento };
}
