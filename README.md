# MEJK POS · Sistema de Punto de Venta

**Proyecto final · Desarrollo con .NET (ITLA) · Prof. Gerald A. Silverio Serrata · Grupo #3**

Sistema de punto de venta para una tienda de informática: categorías, productos, clientes, inventario, ventas con factura automática y reportes.
Hecho con **ASP.NET Core MVC (.NET 10)**, **Entity Framework Core (Code First)** y **SQL Server**, con **arquitectura Onion** en cuatro proyectos.

## Integrantes

| # | Integrante | Módulo |
|---|---|---|
| 1 | Moisés Quezada | Arquitectura y base de datos |
| 2 | Esther Severino | Categorías y clientes |
| 3 | Jean Carlos Núñez | Productos e inventario |
| 4 | Kenry Wallace | Facturación y consultas (ventas, factura y reportes) |

El nombre **MEJK** sale de las iniciales de los integrantes en el orden de los módulos: **M**oisés, **E**sther, **J**ean Carlos y **K**enry.

## Funcionalidades

- **Catálogos:** categorías, productos y clientes con listado, detalle, crear, editar y eliminar. Los productos se buscan por nombre y se filtran por categoría.
- **Inventario:** existencias con su estado (disponible, bajo o agotado), movimientos de entrada, salida y ajuste, reporte imprimible y exportación a CSV.
- **Ventas:** se elige el cliente, se agregan uno o varios productos con su cantidad y se ven el subtotal de cada línea y el total antes de confirmar. La venta, sus detalles, la factura y el descuento de stock se guardan en una sola transacción.
- **Factura:** se genera sola al confirmar la venta, con número correlativo (FAC-000001, FAC-000002...), y se puede imprimir o guardar como PDF desde el navegador.
- **Reportes:** ventas por rango de fechas, productos con poco stock y productos más vendidos.
- **Validaciones en español**, tanto en el navegador como en el servidor.
- **Formato dominicano (es-DO):** montos con punto decimal (RD$ 1,250.00) y fechas dd/MM/yyyy, sin importar la configuración regional de la PC.
- **HTML semántico** en las vistas de ventas, factura y reportes (`header`, `section`, `fieldset`, tablas con `caption` y `scope`, `time`, `output`).

---

## Requisitos

- **.NET 10 SDK.** Verifique con `dotnet --list-sdks` (debe aparecer una versión que empiece con 10).
- **Herramienta de Entity Framework (`dotnet-ef`):**
  - Si no la tiene: `dotnet tool install --global dotnet-ef`
  - Si ya la tiene: `dotnet tool update --global dotnet-ef`
- **SQL Server**, con una de estas dos opciones:
  - **Opción A:** Docker Desktop (recomendada, no hay que cambiar nada).
  - **Opción B:** SQL Server instalado en la PC (Express, Developer o LocalDB).

## Cómo ejecutar el proyecto desde cero

Todos los comandos se escriben en una terminal abierta **en la carpeta raíz del repositorio** (donde está este README).

### 1. Clonar el repositorio

```powershell
git clone <enlace-del-repositorio>
cd Sistema-para-punto-de-venta
```

### 2. Preparar SQL Server (elija A o B)

**Opción A: Docker (recomendada)**

```powershell
docker compose -f docker-compose.sql.yaml up -d
```

La primera vez descarga la imagen de SQL Server y puede tardar unos minutos. Después espere unos **30 segundos** a que SQL Server termine de iniciar.
No hay que cambiar nada: la cadena de conexión de `src/PuntoVenta.MVC/appsettings.json` ya apunta a este contenedor (`localhost`, usuario `sa`, contraseña `Itla12345#`).

> Si en la PC ya hay un SQL Server instalado usando el puerto 1433, use la opción B (o detenga ese servicio), porque los dos no pueden usar el mismo puerto.

**Opción B: SQL Server instalado en la PC**

Abra `src/PuntoVenta.MVC/appsettings.json` y reemplace el valor de `"SqlServer"` (dentro de `"ConnectionStrings"`) por el que corresponda a su instalación:

| Instalación | Cadena de conexión |
|---|---|
| Instancia por defecto (Developer o Standard), autenticación de Windows | `Server=localhost;Database=PuntoDeVenta;Trusted_Connection=True;TrustServerCertificate=True` |
| SQL Server Express | `Server=localhost\\SQLEXPRESS;Database=PuntoDeVenta;Trusted_Connection=True;TrustServerCertificate=True` |
| LocalDB (viene con Visual Studio) | `Server=(localdb)\\MSSQLLocalDB;Database=PuntoDeVenta;Trusted_Connection=True;TrustServerCertificate=True` |

En JSON la barra invertida se escribe doble (`\\`), tal como aparece en la tabla. Ejemplo con SQL Server Express:

```json
"ConnectionStrings": {
  "SqlServer": "Server=localhost\\SQLEXPRESS;Database=PuntoDeVenta;Trusted_Connection=True;TrustServerCertificate=True"
}
```

### 3. Crear la base de datos (migraciones y datos iniciales)

```powershell
dotnet ef database update --project src/PuntoVenta.Infrastructure --startup-project src/PuntoVenta.MVC
```

Debe terminar con `Done.`. Esto crea la base de datos `PuntoDeVenta`, sus tablas y carga los datos iniciales.

### 4. Ejecutar la aplicación

```powershell
dotnet run --project src/PuntoVenta.MVC
```

Abra en el navegador: **http://localhost:5267**

> Al iniciar, la aplicación también aplica las migraciones y carga los datos iniciales por su cuenta. Si el paso 3 diera algún problema, `dotnet run` crea la base de datos igualmente. Si SQL Server no responde, la consola muestra un mensaje en español indicando qué revisar.

---

## Datos iniciales (seed)

Se cargan automáticamente, solo si las tablas están vacías (nunca duplican ni borran datos):

- **4 categorías:** Periféricos, Impresión, Almacenamiento y memorias, Redes y cables.
- **16 productos** de informática (teclados, mouse, mousepads, impresoras, tinta, discos, memorias, routers y cables) con precio y stock. Algunos sirven para probar reglas:
  - **Impresora multifuncional Epson EcoTank L3250** tiene solo **4** unidades y **Audífonos con micrófono USB** solo **3** (regla de stock).
  - **Tóner HP 150A negro** está **agotado** (no aparece en la pantalla de venta).
- **5 clientes:** Consumidor Final, Moises Quezada, Esther Severino, Jean Carlos Nuñez y Ferretería TEAM CALVO SRL.

Los datos están en `src/PuntoVenta.Infrastructure/Implementations/Seed/DatosIniciales.cs`. Se ejecutan con `UseSeeding` y `UseAsyncSeeding` de EF Core (configurados en `AddInfrastructure`), al correr `dotnet ef database update` y al iniciar la aplicación.

El negocio de ejemplo es **MEJK Tecnología**; sus datos aparecen en la factura (ver "Personalizar el nombre y los datos del negocio").

## Guía rápida de prueba

1. **Catálogos:** en Categorías, Productos y Clientes se puede listar, ver el detalle, crear, editar y eliminar. Si guarda un formulario vacío, los mensajes de validación salen en español.
2. **Buscar productos:** en Productos escriba "mouse" y pulse Filtrar. El listado muestra la categoría de cada producto, y al crear o editar la categoría se elige en una lista desplegable.
3. **Nueva venta:** elija un cliente, agregue productos con su cantidad y vea el subtotal de cada línea y el total. Al pulsar **Confirmar venta** se abre la factura **FAC-000001**.
4. **Regla de stock:** intente agregar 5 unidades de "Impresora multifuncional Epson EcoTank L3250" (solo hay 4): no lo permite. La misma regla está en el servidor, en `VentaService` (capa Application).
5. **Factura:** use el botón **Imprimir / Guardar PDF**. Se puede volver a abrir desde **Ventas → Factura**.
6. **Reglas de eliminación:** después de vender, intente eliminar ese producto o ese cliente, o una categoría que tenga productos: aparece un mensaje y no se elimina.
7. **Reportes:** ventas por rango de fechas, productos con poco stock y productos más vendidos.

## Dónde está cada requisito del PDF

| Requisito | Dónde está |
|---|---|
| Arquitectura Onion en 4 proyectos | `src/` (ver la sección Arquitectura) |
| Inyección de dependencias con Scoped | `AddApplication()` en Application y `AddInfrastructure()` en Infrastructure |
| Code First: DbContext, relaciones, migraciones y seed | `PuntoVentaContext`, `Implementations/Configurations/`, `Migrations/`, `Implementations/Seed/` |
| CRUD de categorías, clientes y productos con validaciones en español | `CategoriasController`, `ClientesController`, `ProductosController` y sus vistas |
| Vistas Razor con tag helpers y validación en el cliente y en el servidor | `Views/`, `Views/Shared/_ValidationScriptsPartial.cshtml` (mensajes del navegador) y `Program.cs` (mensajes del servidor) |
| Regla de stock, cantidad mayor que 0 y al menos un producto | `PuntoVenta.Application/Services/VentaService.cs` |
| Venta, detalles, factura y stock en una sola transacción | `VentaRepository.RegistrarAsync` |
| Factura automática con número correlativo (FAC-000001...) | `VentaRepository.RegistrarAsync` |
| Listado y detalle de ventas (sin editar ni eliminar) | `VentasController`: `Index` y `Details` |
| Factura lista para imprimir | `Views/Ventas/Factura.cshtml` |
| Opcional: reportes | `ReportesController`, filtro de fechas en `Ventas`, reporte de stock bajo en `Inventario` |

## Arquitectura (Onion)

```text
src/
├── PuntoVenta.Domain           Entidades (Models) e interfaces de repositorio. No referencia a nadie.
├── PuntoVenta.Application      Servicios con las reglas de negocio y ViewModels. Referencia a Domain.
├── PuntoVenta.Infrastructure   DbContext, configuraciones de EF, repositorios, migraciones y seed.
│                               Referencia a Application y Domain.
└── PuntoVenta.MVC              Controladores, vistas y Program.cs. Referencia a Application e
                                Infrastructure (Infrastructure solo para registrar servicios).
```

- Los controladores **no** usan el DbContext: dependen de interfaces de servicios de Application (`IVentaService`, `IProductoService`, ...).
- El DbContext, los repositorios y los servicios se registran como **Scoped** (una instancia por petición).
- Documentación de los módulos: `docs/Productos-Categorias-Inventario.md` y `docs/Ventas-Facturacion.md`.

## Personalizar el nombre y los datos del negocio

En `src/PuntoVenta.MVC/appsettings.json`:

```json
"Sistema": {
  "Nombre": "MEJK POS",
  "Grupo": "Grupo #3"
},
"Negocio": {
  "Nombre": "MEJK Tecnología",
  "Rnc": "000-00000-0",
  "Direccion": "Calle Principal #3, Santo Domingo, República Dominicana",
  "Telefono": "809-000-0000"
}
```

- **Sistema:** nombre que aparece en el menú, la portada y el pie de página.
- **Negocio:** datos que aparecen en la factura (son de ejemplo).

## Docker (opcional): ejecutar también la aplicación en un contenedor

Para la evaluación basta con la opción A (solo la base de datos en Docker) y `dotnet run`. Si se quiere ejecutar la aplicación dentro de Docker, primero levante SQL Server (opción A) y espere unos 30 segundos.

**Desarrollo con recarga automática (Hot Reload):**

```powershell
docker compose -f docker-compose.sql.yaml -f docker-compose.dev.yaml up -d
```

**Versión compilada (producción):**

```powershell
docker build -t puntoventa:1.0 .
docker compose -f docker-compose.sql.yaml -f docker-compose.yaml up -d
```

En ambos casos la aplicación queda en **http://localhost:8080**. Para detener, use el mismo comando cambiando `up -d` por `down`.
Los datos de SQL Server se guardan en el volumen `sqlserver-data`, así que detener los contenedores no borra la información.

## Solución de problemas

| Problema | Solución |
|---|---|
| `dotnet ef` no se reconoce | Instale la herramienta (ver Requisitos) y cierre y vuelva a abrir la terminal. |
| "A network-related or instance-specific error..." | SQL Server no está encendido o la cadena de conexión no es la correcta. Con Docker, `docker ps` debe mostrar el contenedor `sql2025`. |
| "Login failed for user 'sa'" justo después de levantar Docker | SQL Server todavía está iniciando: espere 30 segundos y repita el comando. |
| "port is already allocated" al levantar Docker | Ya hay un SQL Server usando el puerto 1433: use la opción B. |
| La página no abre | Use la dirección que muestra la consola al ejecutar `dotnet run` (normalmente http://localhost:5267). |
| No aparecen los productos de ejemplo | La base ya tenía datos: los datos iniciales solo se cargan con las tablas vacías. Vea "Empezar con una base de datos limpia". |

## Empezar con una base de datos limpia

Sirve para dejar la base igual a la que tendrá quien ejecute el proyecto desde cero. **Esto borra todos los datos de esa base.** Cuando pregunte si está seguro, responda `y`:

```powershell
dotnet ef database drop --project src/PuntoVenta.Infrastructure --startup-project src/PuntoVenta.MVC
dotnet ef database update --project src/PuntoVenta.Infrastructure --startup-project src/PuntoVenta.MVC
```

## Para el equipo: crear una migración nueva

```powershell
dotnet ef migrations add NombreDeLaMigracion --project src/PuntoVenta.Infrastructure --startup-project src/PuntoVenta.MVC
```

La contraseña `Itla12345#` que aparece en este repositorio es solo para desarrollo local.
