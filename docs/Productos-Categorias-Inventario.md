# Guía de mantenimiento: Productos, Categorías e Inventario

## Alcance
Esta guía describe los módulos MVC de catálogos e inventario y sus reportes. No modifica ventas, clientes, facturas, infraestructura ni el esquema SQL.

## Flujo de datos
Navegador → controlador MVC → interfaz de servicio Application → servicio → repositorio → SQL Server. La respuesta vuelve a una vista Razor o a un archivo CSV. Los controladores no consultan directamente el DbContext. IProductoService e ICategoriaService se reciben por inyección de dependencias.

## Archivos y responsabilidades
Todos los archivos MVC indicados están bajo src/PuntoVenta.MVC.

| Archivo | Responsabilidad |
|---|---|
| Controllers/ProductosController.cs | CRUD, búsqueda, filtro de categoría, carga de dropdown y manejo de errores. |
| Models/ProductoForm.cs | Datos de entrada y DataAnnotations del producto. |
| Views/Productos/Index.cshtml | Listado y filtros. |
| Views/Productos/Formulario.cshtml | Formulario compartido de creación y edición. |
| Views/Productos/Details.cshtml y Delete.cshtml | Consulta y confirmación de eliminación. |
| Controllers/CategoriasController.cs | CRUD, nombres duplicados y protección de eliminación. |
| Models/CategoriaForm.cs | Datos de entrada de categoría. |
| Views/Categorias/Index.cshtml | Listado y conteo de productos. |
| Views/Categorias/Create.cshtml | Formulario compartido de creación y edición. |
| Views/Categorias/Details.cshtml y Delete.cshtml | Detalle y confirmación. |
| Controllers/InventarioController.cs | Indicadores, filtros, movimientos, reporte y CSV. |
| Models/AjusteInventarioForm.cs | Id, tipo y cantidad del movimiento. |
| Views/Inventario/Index.cshtml | Dashboard, filtros y enlaces de reportes. |
| Views/Inventario/Ajustar.cshtml | Formulario y vista previa JavaScript. |
| Views/Inventario/Reporte.cshtml | HTML independiente con CSS de impresión A4. |
| Views/Shared/_Layout.cshtml | Enlaces de navegación de los módulos. |

## Productos
Index filtra por nombre y categoría en memoria. CargarCategorias prepara SelectList y diccionario de nombres. Create y Edit usan Formulario; Guardar valida ModelState, construye Producto y llama a CrearAsync o ActualizarAsync. Si hay errores, vuelve a cargar categorías para no perder el dropdown. Details consulta por Id. Delete GET muestra confirmación; Delete POST intenta eliminar y maneja errores de integridad de la base de datos.

No eliminar las validaciones de precio positivo, stock no negativo y categoría válida. Mantener la comprobación del Id de ruta frente al formulario en edición. No cambiar el precio histórico de ventas al editar un producto: esa responsabilidad pertenece al módulo de ventas.

## Categorías
Index cuenta productos agrupados por CategoriaId. El conteo es de registros, no de unidades. Create y Edit comprueban nombres duplicados sin distinguir mayúsculas y espacios exteriores; Edit excluye el propio Id. La descripción es opcional. Delete comprueba productos asociados en el servidor y maneja errores de persistencia. No confiar únicamente en que el botón esté oculto en la vista.

## Inventario
Index obtiene productos y categorías, calcula indicadores globales y luego filtra por nombre, categoría y estado. Estados: agotado = 0; bajo = 1 a 5; disponible = más de 5. Si se cambia el umbral, actualizar controlador, listado, reporte y textos de ayuda.

Ajustar GET carga el producto. Ajustar POST vuelve a consultar el producto y calcula el stock:
- Entrada: stock actual + cantidad.
- Salida: stock actual - cantidad.
- Ajuste: cantidad indicada como stock final.

Entrada y salida requieren cantidad positiva; ajuste permite cero. Se usa long durante el cálculo para detectar desbordamiento antes de convertir a int. No guardar stock negativo ni superior a int.MaxValue. JavaScript muestra el resultado y solicita confirmación; el servidor sigue siendo responsable de validar. Se reutiliza ActualizarAsync conservando los demás campos del producto.

## Reportes
Reporte y ExportarCsv reutilizan Index con los mismos filtros. Los indicadores del dashboard son globales, mientras que los totales del reporte corresponden a las filas filtradas. El valor es Precio × Stock, no costo contable. Reporte.cshtml usa Layout = null y window.print(); el navegador permite imprimir o guardar PDF. No existe un generador PDF en el servidor. CSV usa UTF-8 con BOM, números con cultura invariable y escape de comillas; conservar la mitigación de fórmulas en campos de texto y revisarla si se amplía la exportación.

## Reglas para modificar
- Mantener las interfaces de servicios y no acceder al DbContext desde los controladores.
- Conservar ValidateAntiForgeryToken en operaciones POST y no modificar datos mediante GET.
- Validar ModelState en servidor, aunque exista validación JavaScript.
- Mantener mensajes en español y recargar datos auxiliares si falla un formulario.
- Coordinar cualquier cambio de entidades, migraciones, DI o servicios compartidos con el equipo.
- No cambiar los contratos de ViewBag sin actualizar las vistas que los consumen.

## Limitaciones y mejoras futuras
No existe historial persistente de movimientos. El stock también puede editarse desde Productos. No hay protección específica contra concurrencia: movimientos o ventas simultáneos pueden sobrescribir cambios. La comprobación de categorías duplicadas es de aplicación, no una restricción única SQL. Los filtros y conteos se hacen en memoria. Las reglas adicionales de inventario y categorías están actualmente en MVC; conviene discutir su traslado a Application con el equipo, al igual que los ViewModels. Los controladores capturan DbUpdateException, lo cual acopla MVC a EF Core; una mejora futura sería traducir errores de persistencia en las capas correspondientes. No se realizan estos cambios en esta entrega.

## Pruebas de regresión
Compilar la solución y ejecutar MVC. Probar CRUD de productos y categorías, nombres duplicados, eliminación con asociaciones, stock negativo, salida superior al disponible, ajuste a cero, cancelación de movimiento, filtros, reporte A4/PDF y CSV. Comprobar también la eliminación de un producto asociado a una venta real cuando el módulo de ventas esté integrado. Verificar los datos en SQL Server y repetir pruebas después de integrar cambios del equipo.
