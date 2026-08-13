# Sistema Web de Control de Inventario para una Papelería

Aplicación web desarrollada en **C# con ASP.NET Core MVC (.NET 8)** para el control de
inventario de una papelería, según el documento de requerimientos adjunto y los bocetos
de interfaz proporcionados.

## Requisitos previos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- **MySQL Server** (5.7+ u 8.x) instalado y corriendo localmente (o accesible por red)
- (Opcional) Visual Studio 2022 o VS Code con la extensión de C#

El proyecto usa **MySQL** como motor de base de datos, a través del proveedor
[Pomelo.EntityFrameworkCore.MySql](https://github.com/PomeloFoundation/Pomelo.EntityFrameworkCore.MySql).

## Configurar la base de datos

1. Crea la base de datos vacía en tu servidor MySQL (EF Core crea las tablas, pero la
   base de datos en sí debe existir primero):
   ```sql
   CREATE DATABASE InventarioPapeleria CHARACTER SET utf8mb4;
   ```
2. Edita la cadena de conexión en `appsettings.json` con tus credenciales reales:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "server=localhost;port=3306;database=InventarioPapeleria;user=root;password=TU_PASSWORD_AQUI"
   }
   ```

## Cómo ejecutar el proyecto

```bash
cd InventarioPapeleria
dotnet restore
dotnet run
```

Al iniciar, la aplicación:
1. Crea automáticamente todas las tablas en la base de datos MySQL (`Database.EnsureCreated()`), incluyendo las de Identity y la tabla `Productos`.
2. Crea los roles **Administrador** y **Estandar**.
3. Crea un usuario administrador de prueba:
   - **Usuario:** `admin@empresaejemplo.com`
   - **Contraseña:** `Admin123`
4. Carga 5 productos de ejemplo para el módulo de inventario.

Abre el navegador en la URL que indique la consola (normalmente `https://localhost:5001`
o `http://localhost:5000`).

> Se recomienda cambiar la contraseña del usuario administrador desde
> **Ajustes → Cambio de contraseña** después del primer inicio de sesión.

## Estructura del proyecto

```
InventarioPapeleria/
├── Controllers/
│   ├── AccountController.cs     RF-01 Inicio de sesión / registro
│   ├── HomeController.cs        Dashboard
│   ├── ProductosController.cs   RF-02, RF-03, RF-04, RF-05 (CRUD de productos)
│   ├── ReportesController.cs    RF-06 Generación de reportes
│   ├── UsuariosController.cs    RF-07 Administración de usuarios (solo Administrador)
│   └── AjustesController.cs     Datos de empresa + cambio de contraseña
├── Models/
│   ├── Producto.cs
│   ├── ApplicationUser.cs
│   └── ViewModels.cs
├── Data/
│   ├── ApplicationDbContext.cs  Contexto EF Core + datos semilla de productos
│   └── SeedData.cs              Creación de roles y usuario administrador
├── Views/                       Vistas Razor (Login, Productos, Reportes, Ajustes, Usuarios)
└── wwwroot/css/site.css         Estilos del sistema (encabezado + menú lateral)
```

## Requerimientos funcionales cubiertos

| RF | Descripción | Dónde |
|----|-------------|-------|
| RF-01 | Inicio de sesión con usuario y contraseña | `AccountController` / `Views/Account/Login.cshtml` |
| RF-02 | Registro de nuevos productos | `ProductosController.Create` |
| RF-03 | Consulta de productos (con buscador y paginación) | `ProductosController.Index` |
| RF-04 | Modificación de productos | `ProductosController.Edit` |
| RF-05 | Eliminación de productos (con confirmación) | `ProductosController.Delete` |
| RF-06 | Generación de reportes de inventario (+ exportar CSV) | `ReportesController` |
| RF-07 | Administración de usuarios | `UsuariosController` (rol Administrador) |

## Notas técnicas

- La autenticación usa **ASP.NET Core Identity** con cookies.
- La conexión a MySQL se configura en `Program.cs` con:
  ```csharp
  options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
  ```
- Las tablas se crean con `Database.EnsureCreated()`, por lo que el proyecto **no
  requiere** los paquetes `Microsoft.EntityFrameworkCore.Design` ni `...Tools` para
  funcionar (se dejaron fuera a propósito para evitar conflictos de versiones de NuGet).
  Si más adelante quieres usar migraciones de Entity Framework en lugar de
  `EnsureCreated()`, agrega estos dos paquetes al `.csproj` y luego ejecuta:
  ```bash
  dotnet tool install --global dotnet-ef
  dotnet add package Microsoft.EntityFrameworkCore.Design
  dotnet ef migrations add InicialInventario
  dotnet ef database update
  ```
  y reemplaza `EnsureCreated()` por `Database.Migrate()` en `Program.cs`.
- Si tu servidor MySQL usa un puerto distinto a 3306, o te conectas por socket/host
  remoto, ajusta la cadena de conexión en `appsettings.json` en consecuencia.
- El módulo "Ventas" aparece en el menú lateral (igual que en los bocetos) pero está
  deshabilitado, ya que quedó fuera del alcance de esta versión (ver Documento de
  Requerimientos, sección 3).
- Los datos de la empresa (Ajustes) se leen de `appsettings.json` → `EmpresaConfig`;
  para producción se recomienda moverlos a una tabla en la base de datos.
