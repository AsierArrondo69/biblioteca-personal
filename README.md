# Biblioteca Personal

Biblioteca personal para organizar videojuegos, discos de música y libros.

## Requisitos

- Windows.
- .NET 10 SDK.
- SQL Server LocalDB, incluido con Visual Studio o instalable con SQL Server Express LocalDB.

Comprueba que LocalDB está instalado y arranca la instancia:

```powershell
sqllocaldb info
sqllocaldb start MSSQLLocalDB
```

LocalDB se usa únicamente para desarrollo en Windows. Producción usa Azure SQL Database.

## Ejecutar en Windows

Inicia la aplicación web directamente con el perfil `http`:

```powershell
dotnet run --project src\BibliotecaPersonal.Web\BibliotecaPersonal.Web.csproj --launch-profile http
```

En Development, la web conecta con SQL Server LocalDB y, al iniciar, aplica las migraciones pendientes y carga una cuenta de demostración de forma idempotente. Para otros entornos configura `ConnectionStrings__library` mediante variables de entorno, Key Vault o secretos de usuario; no guardes conexiones ni secretos de producción en el repositorio. Para aplicar manualmente las migraciones desde la raíz:

```powershell
dotnet tool restore
dotnet ef database update --project src\BibliotecaPersonal.Infrastructure\BibliotecaPersonal.Infrastructure.csproj --startup-project src\BibliotecaPersonal.Web\BibliotecaPersonal.Web.csproj
```

Para cambiar la base, asigna otra cadena a `ConnectionStrings__library`. Para reiniciarla desde cero, detén la aplicación y elimina la base conectada con:

```powershell
dotnet ef database drop --force --project src\BibliotecaPersonal.Infrastructure\BibliotecaPersonal.Infrastructure.csproj --startup-project src\BibliotecaPersonal.Web\BibliotecaPersonal.Web.csproj
```

Al volver a iniciar, Development recreará el esquema mediante migraciones. Puedes detener LocalDB cuando no la uses con `sqllocaldb stop MSSQLLocalDB`.

La navegación permite administrar videojuegos, discos y libros. Para libros se registran autor, ISBN, editorial, idioma y páginas; para música, artista, sello, formato, país y pistas.

## Telemetría en Aspire

En Visual Studio, selecciona `BibliotecaPersonal.AppHost` como proyecto de inicio y pulsa F5. También puedes iniciarlo desde la terminal:

```powershell
dotnet run --project src\BibliotecaPersonal.AppHost\BibliotecaPersonal.AppHost.csproj
```

El AppHost ejecuta la web como un proceso local y exporta telemetría OTLP al dashboard. Para cambiar la ubicación de la base de datos, configura `ConnectionStrings__library`.