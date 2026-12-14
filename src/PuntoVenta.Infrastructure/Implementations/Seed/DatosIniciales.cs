using Microsoft.EntityFrameworkCore;
using PuntoVenta.Domain.Models;

namespace PuntoVenta.Infrastructure.Implementations.Seed
{
    /* Comentario de Kenry: se agregaron los DATOS INICIALES (seed) que pide el PDF ("migraciones y datos iniciales (seed)"). Antes la base de datos se creaba vacía.
    - ¿Cuándo se ejecuta? (ver AddInfrastructure en DependencyInjection.cs)
    - Al correr "dotnet ef database update"  -> EF llama a UseSeeding.
    - Al iniciar la aplicación (Program.cs llama a MigrateAsync) -> EF llama a UseAsyncSeeding.
    - Solo inserta datos si la tabla está vacía, así nunca duplica ni borra información.
    - Negocio de ejemplo: una tienda de informática.
    */
    public static class DatosIniciales
    {
        public static void Cargar(DbContext context)
        {
            CargarClientes(context);
            CargarCategoriasYProductos(context);
        }

        private static void CargarClientes(DbContext context)
        {
            // Si ya hay clientes, no se hace nada
            if (context.Set<Cliente>().Any())
            {
                return;
            }

            context.Set<Cliente>().AddRange(
                new Cliente { Nombre = "Consumidor Final", CedulaRnc = "00000000000", Telefono = "8090000000", Correo = "consumidorfinal@grupo3.com" },
                new Cliente { Nombre = "Moises Quezada", CedulaRnc = "00100000001", Telefono = "8095550101", Correo = "MoisesQuezada@grupo3.com" },
                new Cliente { Nombre = "Esther Severino", CedulaRnc = "40200000002", Telefono = "8295550102", Correo = "EstherSev@grupo3.com" },
                // El correo va sin ñ: la validación de correo del navegador no acepta la ñ
                new Cliente { Nombre = "Jean Carlos Nuñez", CedulaRnc = "00100000003", Telefono = "8495550103", Correo = "JeanCNunez@grupo3.com" },
                new Cliente { Nombre = "Kenry Wallace", CedulaRnc = "40200000004", Telefono = "8095550104", Correo = "kenrywallace@grupo3.com" },
                new Cliente { Nombre = "Ferretería TEAM CALVO SRL", CedulaRnc = "130000004", Telefono = "8095550104", Correo = "compras@elcalvo.com" }
            );

            context.SaveChanges();
        }

        private static void CargarCategoriasYProductos(DbContext context)
        {
            // Si ya hay categorías o productos, no se hace nada
            if (context.Set<Categoria>().Any() || context.Set<Producto>().Any())
            {
                return;
            }

            var perifericos = new Categoria { Nombre = "Periféricos", Descripcion = "Teclados, mouse, mousepads y audífonos." };
            var impresion = new Categoria { Nombre = "Impresión", Descripcion = "Impresoras, tinta y tóner." };
            var almacenamiento = new Categoria { Nombre = "Almacenamiento y memorias", Descripcion = "Discos sólidos, memorias USB y memorias RAM." };
            var redes = new Categoria { Nombre = "Redes y cables", Descripcion = "Routers, cables y regletas." };

            context.Set<Categoria>().AddRange(perifericos, impresion, almacenamiento, redes);

            context.Set<Producto>().AddRange(
                new Producto { Nombre = "Teclado USB Logitech K120", Precio = 850.00m, Stock = 25, Categoria = perifericos },
                new Producto { Nombre = "Mouse inalámbrico Logitech M185", Precio = 1150.00m, Stock = 30, Categoria = perifericos },
                new Producto { Nombre = "Combo teclado y mouse inalámbrico Logitech MK270", Precio = 2150.00m, Stock = 12, Categoria = perifericos },
                new Producto { Nombre = "Mousepad ergonómico con gel", Precio = 450.00m, Stock = 40, Categoria = perifericos },
                // Poco stock a propósito (aparece como "Bajo" en Inventario)
                new Producto { Nombre = "Audífonos con micrófono USB", Precio = 1600.00m, Stock = 3, Categoria = perifericos },

                // Poco stock a propósito: sirve para probar la regla "no vender más que el stock"
                new Producto { Nombre = "Impresora multifuncional Epson EcoTank L3250", Precio = 13500.00m, Stock = 4, Categoria = impresion },
                new Producto { Nombre = "Impresora láser HP LaserJet M111w", Precio = 9800.00m, Stock = 6, Categoria = impresion },
                new Producto { Nombre = "Botella de tinta Epson 544 negra", Precio = 650.00m, Stock = 50, Categoria = impresion },
                // Agotado a propósito: no aparece en la pantalla de venta
                new Producto { Nombre = "Tóner HP 150A negro", Precio = 3900.00m, Stock = 0, Categoria = impresion },

                new Producto { Nombre = "Disco sólido SSD Kingston A400 480 GB", Precio = 2450.00m, Stock = 20, Categoria = almacenamiento },
                new Producto { Nombre = "Memoria USB SanDisk 64 GB", Precio = 550.00m, Stock = 60, Categoria = almacenamiento },
                new Producto { Nombre = "Memoria RAM DDR4 8 GB 3200 MHz", Precio = 1850.00m, Stock = 15, Categoria = almacenamiento },

                new Producto { Nombre = "Router WiFi TP-Link Archer C6", Precio = 3200.00m, Stock = 8, Categoria = redes },
                new Producto { Nombre = "Cable HDMI 2 metros", Precio = 350.00m, Stock = 45, Categoria = redes },
                new Producto { Nombre = "Cable de red Cat 6 de 3 metros", Precio = 250.00m, Stock = 40, Categoria = redes },
                new Producto { Nombre = "Regleta con protector de voltaje (6 tomas)", Precio = 950.00m, Stock = 18, Categoria = redes }
            );

            context.SaveChanges();
        }
    }
}