# DiaryApp

Resumen
-------
DiaryApp es una aplicación web simple para llevar un diario personal. Permite crear, leer, editar y eliminar entradas del diario (CRUD). Cada entrada tiene:
- `Id` (int)
- `Title` (string, validado: requerido, 3-100 caracteres)
- `Content` (string, requerido)
- `Created` (DateTime, se inicializa con la fecha actual)

La aplicación usa ASP.NET Core (controladores y vistas), Entity Framework Core para persistir datos en SQL Server y Bootstrap para estilos. El proyecto incluye datos iniciales (seeding) con tres entradas.

Características principales
- CRUD completo para `DiaryEntry` desde `DiaryEntryController` y vistas asociadas.
- Validación de modelo (`[Required]`, `[StringLength]`) en `DiaryEntry`.
- `ApplicationDbContext` con `DbSet<DiaryEntry>` y datos semilla.
- Ruteo: la ruta por defecto apunta a `DiaryEntry/Index`.

Tecnologías
- .NET 9 / C# 13
- ASP.NET Core MVC (Controllers + Views)
- Entity Framework Core (SQL Server)
- Bootstrap, jQuery

Requisitos
- .NET 9 SDK instalado: https://dotnet.microsoft.com
- SQL Server o LocalDB accesible (se usa la cadena de conexión `DefaultConnection` en `appsettings.json`)
- (Opcional) `dotnet-ef` para aplicar migraciones: `dotnet tool install --global dotnet-ef`

Cómo ejecutar después de clonar o descargar
-----------------------------------------
1. Clonar o descargar el repositorio:

   git clone <URL_DEL_REPOSITORIO>
   cd DiaryApp/DiaryApp

2. Actualizar la cadena de conexión

   Edita `appsettings.json` (ubicado en la carpeta del proyecto `DiaryApp`) y configura la clave `ConnectionStrings:DefaultConnection` apuntando a tu instancia de SQL Server.

   Ejemplos:
   - LocalDB (Windows):
     "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=DiaryAppDb;Trusted_Connection=True;MultipleActiveResultSets=true"

   - SQL Server (ejemplo con usuario/contraseña):
     "DefaultConnection": "Server=SERVER_NAME;Database=DiaryAppDb;User Id=sa;Password=TuPassword;MultipleActiveResultSets=true"

3. Restaurar paquetes y (opcional) instalar herramientas EF:

   dotnet restore
   dotnet tool install --global dotnet-ef

4. Aplicar migraciones a la base de datos (crea la tabla y datos semilla):

   dotnet ef database update

   Nota: si tienes múltiples proyectos en la solución, ejecuta el comando desde la carpeta del proyecto `DiaryApp` o utiliza `--project`/`--startup-project` según corresponda.

5. Ejecutar la aplicación:

   dotnet run

   Por defecto la aplicación iniciará y mostrará las URLs en la consola (por ejemplo `https://localhost:5001`). La ruta por defecto muestra la lista de entradas: `/DiaryEntry`.

6. Usar la aplicación

   - Ir a `/DiaryEntry` para ver las entradas.
   - Crear, editar o eliminar entradas usando la interfaz web.