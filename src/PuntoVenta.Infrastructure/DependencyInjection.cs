using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PuntoVenta.Domain.Interfaces;
using PuntoVenta.Infrastructure.Implementations.DbContexts;
using PuntoVenta.Infrastructure.Implementations.Repositories;
using PuntoVenta.Infrastructure.Implementations.Seed;
using System;
using System.Collections.Generic;
using System.Text;

namespace PuntoVenta.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
        {
            // AddDbContext registra el DbContext como Scoped (una instancia por petición).
            services.AddDbContext<PuntoVentaContext>(options =>
                options.UseSqlServer(
                    configuration.GetConnectionString("SqlServer"))
                /* Comentario de Kenry: datos iniciales (seed). Faltaban y el PDF los pide.
                - UseSeeding lo usa "dotnet ef database update"; UseAsyncSeeding lo usa MigrateAsync() al iniciar la app (Program.cs). Ver Implementations/Seed/DatosIniciales.cs
                */
                .UseSeeding((context, _) =>
                {
                    DatosIniciales.Cargar(context);
                })
                .UseAsyncSeeding((context, _, cancellationToken) =>
                {
                    DatosIniciales.Cargar(context);
                    return Task.CompletedTask;
                }));

            // Repositorios: Scoped, igual que el DbContext
            services.AddScoped<ICategoriaRepository, CategoriaRepository>();
            services.AddScoped<IClienteRepository, ClienteRepository>();
            services.AddScoped<IProductoRepository, ProductoRepository>();
            services.AddScoped<IVentaRepository, VentaRepository>();
            services.AddScoped<IDetalleVentaRepository, DetalleVentaRepository>();
            services.AddScoped<IFacturaRepository, FacturaRepository>();

            return services;
        }
    }
}
