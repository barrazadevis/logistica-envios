using System.Text.Json.Serialization;
using LogisticaEnvios.Api.Configuracion;
using LogisticaEnvios.Api.Errores;
using LogisticaEnvios.Application;
using LogisticaEnvios.Infrastructure;
using LogisticaEnvios.Infrastructure.Persistencia.Semilla;
using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddAplicacion()
    .AddInfraestructura(builder.Configuration)
    .AddAutenticacionJwt()
    .AddDocumentacionSwagger()
    .AddProblemDetails()
    .AddExceptionHandler<ManejadorExcepciones>();

builder.Services
    .AddControllers(o =>
    {
        // Sin text/plain: la API solo responde JSON.
        o.OutputFormatters.RemoveType<StringOutputFormatter>();
        // Los errores de validación nombran los campos como en el JSON: remitente.primerNombre.
        o.ModelMetadataDetailsProviders.Add(new SystemTextJsonValidationMetadataProvider());
    })
    .AddJsonOptions(o =>
    {
        o.JsonSerializerOptions.NumberHandling = JsonNumberHandling.Strict;
        o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false));
    });

builder.Services.AddCors(o => o.AddDefaultPolicy(p => p
    .WithOrigins(builder.Configuration.GetSection("Cors:Origenes").Get<string[]>() ?? [])
    .AllowAnyHeader()
    .AllowAnyMethod()));

var app = builder.Build();

await using (var ambito = app.Services.CreateAsyncScope())
    await ambito.ServiceProvider.GetRequiredService<IInicializadorBaseDatos>().InicializarAsync();

app.UseExceptionHandler();
// Da cuerpo ProblemDetails a las respuestas de error vacías, como los 401 y 403.
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseHsts();
    app.UseHttpsRedirection();
}

app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

await app.RunAsync();

/// <summary>Visible para las pruebas de integración.</summary>
public partial class Program;
