using System.Globalization;
using Microsoft.EntityFrameworkCore;
using PuntoVenta.Infrastructure.Implementations.DbContexts;
using PuntoVenta.Application;
using PuntoVenta.Infrastructure;

// Comentario de Kenry: se fija la cultura es-DO (República Dominicana) para que la app funcione igual en cualquier PC. Sin esto, en una PC con formato regional que use coma decimal (por ejemplo es-ES), un precio "225.00" se leía como 22500 y los montos se mostraban distinto.
// Con es-DO: punto decimal (225.50) y fechas dd/MM/yyyy.
var culturaDominicana = new CultureInfo("es-DO");
CultureInfo.DefaultThreadCurrentCulture = culturaDominicana;
CultureInfo.DefaultThreadCurrentUICulture = culturaDominicana;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews(opciones =>
{
    // Comentario de Kenry: mensajes de validación en español.
    // Por defecto ASP.NET Core muestra estos mensajes en inglés, por ejemplo "The value '' is invalid."
    opciones.ModelBindingMessageProvider.SetValueMustNotBeNullAccessor(valor => "Este campo es obligatorio.");
    opciones.ModelBindingMessageProvider.SetMissingBindRequiredValueAccessor(campo => $"El campo {campo} es obligatorio.");
    opciones.ModelBindingMessageProvider.SetMissingKeyOrValueAccessor(() => "Este campo es obligatorio.");
    opciones.ModelBindingMessageProvider.SetAttemptedValueIsInvalidAccessor((valor, campo) => $"El valor '{valor}' no es válido para {campo}.");
    opciones.ModelBindingMessageProvider.SetNonPropertyAttemptedValueIsInvalidAccessor(valor => $"El valor '{valor}' no es válido.");
    opciones.ModelBindingMessageProvider.SetUnknownValueIsInvalidAccessor(campo => $"El valor indicado no es válido para {campo}.");
    opciones.ModelBindingMessageProvider.SetNonPropertyUnknownValueIsInvalidAccessor(() => "El valor indicado no es válido.");
    opciones.ModelBindingMessageProvider.SetValueIsInvalidAccessor(valor => $"El valor '{valor}' no es válido.");
    opciones.ModelBindingMessageProvider.SetValueMustBeANumberAccessor(campo => $"El campo {campo} debe ser un número.");
    opciones.ModelBindingMessageProvider.SetNonPropertyValueMustBeANumberAccessor(() => "El campo debe ser un número.");
});

builder.Services.AddApplication();

builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

// Aplicar migraciones automáticamente (y cargar los datos iniciales / seed)
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider
        .GetRequiredService<PuntoVentaContext>();

    // Comentario de Kenry: si SQL Server no responde, se muestra un mensaje claro en la consola que indica qué revisar, en lugar de solo el error técnico.
    try
    {
        await dbContext.Database.MigrateAsync();
    }
    catch (Exception ex)
    {
        Console.WriteLine();
        Console.WriteLine("**************************************************************************");
        Console.WriteLine(" No se pudo crear o actualizar la base de datos.");
        Console.WriteLine(" Revise que SQL Server esté encendido y que la cadena de conexión \"SqlServer\"");
        Console.WriteLine(" de src/PuntoVenta.MVC/appsettings.json sea correcta (ver README.md).");
        Console.WriteLine(" Detalle: " + ex.Message);
        Console.WriteLine("**************************************************************************");
        Console.WriteLine();
        throw;
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
