# La Económica MVC

Aplicación web desarrollada con **ASP.NET Core MVC (.NET 8)** para registrar y consultar productos de la tienda **La Económica**, usando **PostgreSQL** y **Entity Framework Core 8**.

## Tecnologías

- ASP.NET Core MVC (.NET 8)
- C#
- PostgreSQL
- Entity Framework Core 8 + Npgsql
- Bootstrap 5
- Razor Views
- Repository Pattern
- Inyección de dependencias
- Data Annotations (validaciones cliente y servidor)

## Estructura principal

- `Controllers/ProductosController.cs` - Controlador MVC de productos.
- `Models/Producto.cs` - Entidad con validaciones.
- `Data/ApplicationDbContext.cs` - DbContext de EF Core.
- `Interfaces/IProductoRepository.cs` - Contrato del repositorio.
- `Repositories/ProductoRepository.cs` - Implementación del repositorio.
- `Views/Productos/Index.cshtml` - Listado de productos.
- `Views/Productos/Create.cshtml` - Formulario de registro.
- `Views/Shared/_Layout.cshtml` - Layout principal.

## Requisitos previos

- .NET SDK 8.0
- PostgreSQL (local o remoto)
- Herramienta EF Core (`dotnet-ef`)

## Configuración de la base de datos

1. Abra `appsettings.json`.
2. Reemplace `REEMPLAZAR_CONTRASENA` por la contraseña real de su usuario PostgreSQL.
3. Ajuste `Host`, `Port`, `Username` o `Database` si su entorno es diferente.

Cadena de conexión esperada:

```json
"ConnectionStrings": {
  "DefaultConnection": "Host=localhost;Port=5432;Database=LaEconomicaMVCDB;Username=postgres;Password=SU_CONTRASENA"
}
```

> **Nota:** No publique credenciales reales en GitHub.

## Instalación y ejecución

Desde la carpeta del proyecto (`D:\Actividad8\LaEconomicaMVC`):

```bash
dotnet restore
dotnet build
```

### Crear/aplicar migración

La migración inicial ya está incluida en el proyecto (si fue generada). Para aplicarla a PostgreSQL:

```bash
dotnet ef database update
```

Si necesita generar una nueva migración:

```bash
dotnet ef migrations add NombreMigracion
dotnet ef database update
```

### Ejecutar la aplicación

```bash
dotnet run
```

Luego abra en el navegador la URL indicada en consola (por ejemplo `https://localhost:xxxx`).

## Funcionalidades

- Listado de productos registrados desde PostgreSQL.
- Formulario de registro con validaciones en cliente y servidor.
- Mensajes de error en español junto a cada campo.
- Protección CSRF con `ValidateAntiForgeryToken`.
- Guardado asíncrono mediante Repository Pattern.
- Redirección al listado tras un registro exitoso.
- Diseño responsivo con Bootstrap 5.

## Validaciones del producto

- **Nombre:** obligatorio, 3 a 100 caracteres.
- **Descripción:** opcional, máximo 250 caracteres.
- **Precio:** obligatorio, mayor que 0.
- **Stock:** obligatorio, no negativo.
- **Categoría:** obligatoria, máximo 60 caracteres.

## Pruebas sugeridas (manuales)

1. **Formulario vacío:** intentar guardar sin datos y verificar mensajes de validación.
2. **Datos correctos:** registrar `Leche Entera`, precio `8.50`, stock `30`, categoría `Lácteos`.
3. **Registro exitoso:** confirmar redirección al listado y presencia del registro en la tabla/PostgreSQL.
4. **Responsividad:** usar Chrome DevTools (F12 > Toggle Device Toolbar) y probar en vista móvil.

## Evidencias

Ver la carpeta `Evidencias/` y el archivo `Evidencias/README_EVIDENCIAS.md` para la lista de capturas solicitadas.
