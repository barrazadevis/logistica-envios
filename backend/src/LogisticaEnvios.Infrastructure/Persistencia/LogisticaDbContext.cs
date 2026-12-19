using LogisticaEnvios.Domain.Envios;
using LogisticaEnvios.Infrastructure.Persistencia.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogisticaEnvios.Infrastructure.Persistencia;

internal sealed class LogisticaDbContext(DbContextOptions<LogisticaDbContext> options) : DbContext(options)
{
    public DbSet<ParametroEntity> Parametros => Set<ParametroEntity>();
    public DbSet<RangoEntity> Rangos => Set<RangoEntity>();
    public DbSet<CiudadEntity> Ciudades => Set<CiudadEntity>();
    public DbSet<UsuarioEntity> Usuarios => Set<UsuarioEntity>();
    public DbSet<ConsecutivoEntity> Consecutivos => Set<ConsecutivoEntity>();
    public DbSet<EnvioEntity> Envios => Set<EnvioEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ParametroEntity>(b =>
        {
            b.ToTable("ParametrosNegocio").HasKey(x => x.Codigo);
            b.Property(x => x.Codigo).HasMaxLength(50).IsUnicode(false);
            b.Property(x => x.Valor).HasPrecision(18, 4);
            b.Property(x => x.Descripcion).HasMaxLength(200);
        });

        modelBuilder.Entity<RangoEntity>(b =>
        {
            b.ToTable("RangosValorDeclarado").HasKey(x => x.Codigo);
            b.Property(x => x.Codigo).HasMaxLength(20).IsUnicode(false);
            b.Property(x => x.Hasta).HasPrecision(18, 2);
            b.Property(x => x.Porcentaje).HasPrecision(18, 4);
            b.HasIndex(x => x.Hasta).IsUnique();
        });

        modelBuilder.Entity<CiudadEntity>(b =>
        {
            b.ToTable("Ciudades").HasKey(x => x.Codigo);
            b.Property(x => x.Codigo).HasMaxLength(5).IsUnicode(false);
            b.Property(x => x.Nombre).HasMaxLength(100);
            b.Property(x => x.Departamento).HasMaxLength(100);
        });

        modelBuilder.Entity<UsuarioEntity>(b =>
        {
            b.ToTable("Usuarios").HasKey(x => x.Id);
            b.Property(x => x.NombreUsuario).HasMaxLength(50);
            b.Property(x => x.NombreCompleto).HasMaxLength(150);
            b.Property(x => x.Rol).HasMaxLength(30);
            b.Property(x => x.ContrasenaHash).HasMaxLength(256);
            b.HasIndex(x => x.NombreUsuario).IsUnique();
        });

        modelBuilder.Entity<ConsecutivoEntity>(b =>
        {
            b.ToTable("Consecutivos").HasKey(x => x.Codigo);
            b.Property(x => x.Codigo).HasMaxLength(20).IsUnicode(false);
        });

        modelBuilder.Entity<EnvioEntity>(b =>
        {
            b.ToTable("Envios").HasKey(x => x.NumeroRemesa);
            b.Property(x => x.NumeroRemesa).ValueGeneratedNever();
            b.Property(x => x.LargoM).HasPrecision(9, 4);
            b.Property(x => x.AnchoM).HasPrecision(9, 4);
            b.Property(x => x.AltoM).HasPrecision(9, 4);
            b.Property(x => x.PesoKg).HasPrecision(8, 3);
            b.Property(x => x.ValorDeclarado).HasPrecision(18, 2);
            b.Property(x => x.ValorBruto).HasPrecision(18, 2);
            b.Property(x => x.PorcentajeRecargo).HasPrecision(18, 4);
            b.Property(x => x.CargoValorDeclarado).HasPrecision(18, 2);
            b.Property(x => x.PorcentajeIva).HasPrecision(18, 4);
            b.Property(x => x.Iva).HasPrecision(18, 2);
            b.Property(x => x.Total).HasPrecision(18, 2);
            b.OwnsOne(x => x.Remitente, ConfigurarPersona);
            b.OwnsOne(x => x.Destinatario, ConfigurarPersona);
            b.Navigation(x => x.Remitente).IsRequired();
            b.Navigation(x => x.Destinatario).IsRequired();
        });
    }

    private static void ConfigurarPersona(OwnedNavigationBuilder<EnvioEntity, PersonaEntity> b)
    {
        b.Property(x => x.TipoDocumento).HasConversion<string>().HasMaxLength(10).IsUnicode(false);
        b.Property(x => x.NumeroDocumento).HasMaxLength(15).IsUnicode(false);
        b.Property(x => x.PrimerNombre).HasMaxLength(Persona.LongitudMaximaNombre);
        b.Property(x => x.SegundoNombre).HasMaxLength(Persona.LongitudMaximaNombre);
        b.Property(x => x.PrimerApellido).HasMaxLength(Persona.LongitudMaximaNombre);
        b.Property(x => x.SegundoApellido).HasMaxLength(Persona.LongitudMaximaNombre);
        b.Property(x => x.CiudadCodigo).HasMaxLength(5).IsUnicode(false);
        b.Property(x => x.CiudadNombre).HasMaxLength(100);
        b.Property(x => x.Direccion).HasMaxLength(Persona.LongitudMaximaDireccion);
        b.Property(x => x.Telefono).HasMaxLength(10).IsUnicode(false);
        b.HasOne<CiudadEntity>().WithMany().HasForeignKey(x => x.CiudadCodigo).OnDelete(DeleteBehavior.Restrict);
    }
}
