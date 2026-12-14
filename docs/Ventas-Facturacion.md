# Parte 4: Facturación y consultas

**Responsable:** Kenry Wallace · Grupo #3

Cubre los módulos 3 (Ventas) y 4 (Factura) de la rúbrica y la parte opcional de reportes.

## Qué hace

- Registrar una venta: elegir el cliente, agregar uno o varios productos con su cantidad y ver el subtotal de cada línea y el total antes de confirmar.
- Validar las reglas de negocio en la capa Application.
- Guardar la venta, sus detalles, la factura y el descuento de stock en **una sola transacción**.
- Generar la factura automáticamente, con número correlativo único (FAC-000001, FAC-000002...).
- Listado y detalle de ventas (las ventas confirmadas no se editan ni se eliminan).
- Factura lista para imprimir, que se puede volver a abrir desde el listado.
- Reportes: ventas por rango de fechas, productos con poco stock y productos más vendidos.

## Recorrido de una venta

1. **Vista `Ventas/Create.cshtml`:** el JavaScript guarda las líneas en una lista, calcula subtotales y total, y crea los campos ocultos `Productos[0].ProductoId`, `Productos[0].Cantidad`, etc.
2. **`VentasController.Create` (POST):** recibe un `RegistrarVentaViewModel` y llama a `IVentaService.RegistrarVentaAsync`. El controlador no usa el DbContext.
3. **`VentaService` (Application):** valida las reglas y arma la `Venta` con sus `DetalleVenta` y su `Factura`.
4. **`VentaRepository.RegistrarAsync` (Infrastructure):** abre la transacción, vuelve a revisar el stock, lo descuenta, asigna el número de factura, guarda todo y hace COMMIT. Si algo falla, hace ROLLBACK.
5. El controlador redirige a **`Ventas/Factura/{id}`**, que muestra la factura recién creada.

## Archivos

| Capa | Archivo | Qué hace |
|---|---|---|
| Domain | `Interfaces/IVentaRepository.cs`, `IDetalleVentaRepository.cs` | Contratos de los repositorios |
| Application | `Services/VentaService.cs` | Reglas de negocio de la venta y reporte de más vendidos |
| Application | `ViewModels/RegistrarVentaViewModel.cs` | Datos que envía la pantalla (cliente y líneas) |
| Application | `ViewModels/ProductoMasVendidoViewModel.cs` | Una fila del reporte de más vendidos |
| Infrastructure | `Repositories/VentaRepository.cs` | Transacción, stock y número de factura |
| Infrastructure | `Repositories/DetalleVentaRepository.cs` | Detalles con su producto (para el reporte) |
| Infrastructure | `Seed/DatosIniciales.cs` | Datos iniciales de una tienda de informática (clientes, categorías y productos) |
| MVC | `Controllers/VentasController.cs` | Listado, nueva venta, detalle y factura |
| MVC | `Controllers/ReportesController.cs` | Menú de reportes y más vendidos |
| MVC | `Views/Ventas/*.cshtml`, `Views/Reportes/*.cshtml` | Pantallas |

## Reglas de negocio (en `VentaService`)

1. El cliente es obligatorio y debe existir.
2. La venta debe tener al menos un producto.
3. La cantidad de cada producto debe ser mayor que 0.
4. No se puede vender más cantidad que el stock disponible.
5. Un producto no puede venir en dos líneas (la pantalla las junta; el servidor lo vuelve a revisar).
6. El total es la suma de los subtotales (precio × cantidad).
7. `PrecioUnitario` guarda el precio del producto en el momento de la venta.

Si una regla no se cumple, el servicio lanza `InvalidOperationException` con un mensaje claro, el controlador lo muestra arriba de la pantalla y no se guarda nada.

## La transacción

Equivale a `BEGIN TRAN ... COMMIT / ROLLBACK` de SQL Server, escrita con EF Core:

```csharp
using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
try
{
    // 1. recargar cada producto, validar y descontar el stock
    // 2. número de factura = cantidad de facturas + 1
    // 3. _context.Ventas.Add(venta); await _context.SaveChangesAsync();
    await transaction.CommitAsync();
}
catch
{
    await transaction.RollbackAsync();
    throw;
}
```

- **Serializable:** mientras se guarda una venta, otra venta al mismo tiempo no puede tomar el mismo stock ni repetir el número de factura.
- **Un solo `SaveChangesAsync`:** guarda la venta y, a través de ella, sus detalles, la factura y los productos con el stock descontado.

## Número de factura

`FAC-` + (cantidad de facturas + 1) con 6 dígitos: `FAC-000001`, `FAC-000002`, ...
Las facturas no se borran nunca (no tienen CRUD), por eso contar y sumar 1 da siempre el siguiente número.
No se usa el `Id` de la venta porque SQL Server puede saltarse valores de identidad (por ejemplo, después de reiniciar el servidor o de una venta que falló), y entonces la numeración no quedaría seguida.

## Validación en el cliente y en el servidor

- **Cliente (JavaScript y jQuery Validation):** no deja agregar cantidad 0, ni más que el stock, ni confirmar sin cliente o sin productos. Evita el doble clic en "Confirmar venta".
- **Servidor:** DataAnnotations en `RegistrarVentaViewModel` y, sobre todo, las reglas de `VentaService`. Aunque alguien salte el JavaScript, el servidor no deja guardar una venta inválida.
- **Mensajes en español:** los del navegador están en `Views/Shared/_ValidationScriptsPartial.cshtml` y los del servidor en `Program.cs` (por defecto ASP.NET los muestra en inglés).

## HTML semántico en las vistas

Las vistas de ventas, factura y reportes usan cada etiqueta según lo que **significa** el contenido, no solo según cómo se ve. Se revisaron con el validador del W3C (Nu HTML Checker) y el HTML no tiene errores. Los IDs que usa el JavaScript no cambiaron.

| Elemento | Dónde | Para qué |
|---|---|---|
| `header` | Encabezado (título y botones) de las páginas y de la factura | Agrupa el título (`h1`) y los botones principales |
| `section` con `h2` | Paso 3 de Nueva venta, cada reporte, datos de la venta y datos del cliente en la factura | Divide la página en partes, cada una con su título |
| `fieldset` y `legend` | Pasos 1 y 2 de Nueva venta, rango de fechas en Reportes | Agrupa controles relacionados; la `legend` es el título del grupo |
| `caption`, `th scope="col"` y `th scope="row"` | Todas las tablas | El lector de pantalla anuncia el título de la tabla y relaciona cada celda con su columna y su fila |
| `time datetime="..."` | Fechas de ventas y facturas | La fecha queda también en un formato que entiende la máquina (2026-12-14T15:30) |
| `output` | Total de la pantalla de venta | Elemento hecho para mostrar el resultado de un cálculo |
| `article`, `address` y `footer` | Factura | La factura es un documento completo; `address` son los datos de contacto del negocio que la emite; `footer` es su pie |
| `dl`, `dt` y `dd` | Detalle de la venta y factura | Pares "dato: valor" (Fecha: 14/12/2026) |
| `nav` | Acciones del detalle y de la factura | Grupo de enlaces para moverse a otras páginas |
| `aside` | Nota en el detalle de la venta | Información complementaria al contenido principal |

## Preguntas que puede hacer el profesor

- **¿Dónde está la regla de stock?** En `VentaService.RegistrarVentaAsync` (capa Application). El repositorio la revisa otra vez dentro de la transacción.
- **¿Qué pasa si algo falla a mitad de la venta?** Se hace ROLLBACK: no se guarda la venta, ni los detalles, ni la factura, ni se descuenta el stock.
- **¿Por qué se guarda `PrecioUnitario` en el detalle?** Para que, si mañana cambia el precio del producto, las ventas y facturas anteriores no cambien.
- **¿Por qué el controlador no usa el DbContext?** Por la arquitectura Onion: el controlador depende de la interfaz `IVentaService` (Application), y solo Infrastructure conoce EF Core y SQL Server.
- **¿Por qué los servicios y repositorios son Scoped?** Porque el DbContext es Scoped (uno por petición). Así, en una misma petición todos comparten el mismo DbContext y la venta completa se guarda en la misma transacción.
- **¿Por qué las ventas no se editan ni se eliminan?** Porque una venta confirmada ya tiene factura y ya descontó stock; cambiarla dañaría el historial. Por eso no existen acciones Edit ni Delete.
- **¿Qué es el seed y cuándo se ejecuta?** Son los datos iniciales. Se cargan con `UseSeeding` al correr `dotnet ef database update` y con `UseAsyncSeeding` cuando la app llama a `MigrateAsync` al iniciar. Solo insertan si las tablas están vacías.
- **¿Cómo se genera la factura "automáticamente"?** El servicio crea el objeto `Factura` junto con la venta y el repositorio le asigna el número dentro de la misma transacción. El usuario no la crea a mano.
- **¿Qué es HTML semántico y dónde lo usaste?** Es usar cada etiqueta según lo que significa el contenido (`header`, `section`, `fieldset`, `caption`, `time`...), no solo `div`. Hace el código más claro y ayuda a los lectores de pantalla. Por ejemplo, en Nueva venta cada paso es un `fieldset` con su `legend`, y el total es un `output`.
- **¿Por qué los montos se ven igual en cualquier PC?** En `Program.cs` se fija la cultura `es-DO`: punto decimal y fechas dd/MM/yyyy. Sin eso, en una PC con formato de coma decimal, un precio de 225.00 podía guardarse como 22500.
