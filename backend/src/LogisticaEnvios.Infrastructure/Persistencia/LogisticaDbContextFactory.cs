using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace LogisticaEnvios.Infrastructure.Persistencia;

/// <summary>Solo lo usa la herramienta <c>dotnet ef</c>.</summary>
internal sealed class LogisticaDbContextFactory : IDesignTimeDbContextFactory<LogisticaDbContext>
{
    public LogisticaDbContext CreateDbContext(string[] args)
    {
        var conexion = Environment.GetEnvironmentVariable("ConnectionStrings__Logistica")
            ?? @"Server=(localdb)\MSSQLLocalDB;Database=LogisticaEnvios;Trusted_Connection=True;TrustServerCertificate=True";

        return new LogisticaDbContext(
            new DbContextOptionsBuilder<LogisticaDbContext>().UseSqlServer(conexion).Options);
    }
}
