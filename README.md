# Biblioteca Personal

Biblioteca personal para organizar videojuegos, discos de música y libros.

## Ejecutar en Windows

Inicia la aplicación web directamente con el perfil `http`:

```powershell
dotnet run --project src\BibliotecaJuegos.Web\BibliotecaPersonal.Web.csproj --launch-profile http
```

SQLite guarda los datos en `BibliotecaPersonal.db`. En Desarrollo, al iniciar la web se aplican las migraciones pendientes y se carga una cuenta de demostración de forma idempotente. En otros entornos, aplica las migraciones desde la raíz:

```powershell
dotnet tool restore
dotnet ef database update --project src\BibliotecaPersonal.Infrastructure\BibliotecaPersonal.Infrastructure.csproj --startup-project src\BibliotecaJuegos.Web\BibliotecaPersonal.Web.csproj
```

La navegación permite administrar videojuegos, discos y libros. Para libros se registran autor, ISBN, editorial, idioma y páginas; para música, artista, sello, formato, país y pistas.

## Telemetría en Aspire

En Visual Studio, selecciona `BibliotecaPersonal.AppHost` como proyecto de inicio y pulsa F5. También puedes iniciarlo desde la terminal:

```powershell
dotnet run --project src\BibliotecaPersonal.AppHost\BibliotecaPersonal.AppHost.csproj
```

El AppHost ejecuta la web como un proceso local y exporta telemetría OTLP al dashboard. Para cambiar la ubicación de la base de datos, configura `ConnectionStrings__library`.