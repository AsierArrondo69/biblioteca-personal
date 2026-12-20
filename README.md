# Biblioteca Personal

Biblioteca personal para organizar videojuegos, discos de música y libros, disponible en **web** y en **móvil** (Android e iOS) con una única base de código de interfaz.

## Plataformas y versiones

| Elemento | Versión / Nota |
|----------|----------------|
| .NET | **.NET 10 (LTS)**. Política: solo versiones LTS; no se usan STS, .NET 11 ni paquetes preview |
| Web | Blazor Web App (Blazor Server per-page) + MudBlazor + PWA |
| Móvil | .NET MAUI Blazor Hybrid (`net10.0-android`, `net10.0-ios`) |
| UI compartida | `BibliotecaPersonal.Shared` (Razor Class Library) |
| API | Minimal APIs con OpenAPI; autenticación por cookie (web) y Bearer (móvil) |

La actualización a la siguiente versión LTS se hará solo cuando esté disponible y estable.

## Estructura de la solución

```
BibliotecaPersonal.slnx
├── BibliotecaPersonal.AppHost            (Aspire: ejecuta Web y API)
├── BibliotecaPersonal.ServiceDefaults
├── BibliotecaPersonal.Domain
├── BibliotecaPersonal.Application        (casos de uso y contratos de cliente)
├── BibliotecaPersonal.Infrastructure     (EF Core, integraciones)
├── BibliotecaPersonal.Shared             (UI Razor compartida)
├── BibliotecaPersonal.Web                (host web + API)
└── BibliotecaPersonal.Maui               (app móvil Blazor Hybrid)
```

Dependencias: Web / Maui -> Shared -> Application -> Domain. Infrastructure solo la usan Web y API. La app móvil nunca accede a la base de datos: usa la API.

> Los nombres definitivos de proyectos y rutas pueden variar según la decisión recogida en `docs/Decision-Multiplataforma.md`.

## Requisitos

- SDK de .NET 10 (fijado en `global.json`).
- Para la app móvil: workload de MAUI (`dotnet workload install maui`). Anota aquí la versión del workload que usa el equipo y el CI.
- Android: Android SDK y un emulador o dispositivo.
- iOS: un Mac (o Visual Studio emparejado con un Mac) y una cuenta de Apple Developer para distribuir.

## Ejecutar la web en Windows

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

## Ejecutar la app móvil (MAUI)

1. Arranca la web/API (sección anterior o con Aspire).
2. Configura la URL de la API para la app móvil (por entorno, sin secretos en el repositorio). Un emulador Android no alcanza `localhost` del equipo: usa `10.0.2.2` o un túnel HTTPS.
3. Ejecuta el proyecto MAUI:

```powershell
dotnet build src\BibliotecaPersonal.Maui\BibliotecaPersonal.Maui.csproj -f net10.0-android
dotnet run --project src\BibliotecaPersonal.Maui\BibliotecaPersonal.Maui.csproj -f net10.0-android
```

En Visual Studio, selecciona `BibliotecaPersonal.Maui` como proyecto de inicio y el emulador o dispositivo de destino.

## Inicio de sesión

- **Web**: ASP.NET Core Identity con cookies y proveedores Microsoft y Google.
- **Móvil**: flujo externo con `WebAuthenticator` (navegador del sistema). El servidor devuelve a la app un código de un solo uso que se canjea por access token y refresh token, guardados en `SecureStorage`.
- Registra en Google y Microsoft los redirect URIs de la web y del esquema personalizado de la app móvil. Las credenciales se configuran con user-secrets o variables de entorno, nunca en el repositorio.

## Telemetría en Aspire

En Visual Studio, selecciona `BibliotecaPersonal.AppHost` como proyecto de inicio y pulsa F5. También puedes iniciarlo desde la terminal:

```powershell
dotnet run --project src\BibliotecaPersonal.AppHost\BibliotecaPersonal.AppHost.csproj
```

El AppHost ejecuta la web y la API como procesos locales y exporta telemetría OTLP al dashboard. Para cambiar la ubicación de la base de datos, configura `ConnectionStrings__library`. La app MAUI no se orquesta con Aspire.

## Pruebas

```powershell
dotnet test
```

Incluyen reglas de duplicados, normalización de ISBN, aislamiento por usuario, API (autorización) y clientes HTTP.

## Reglas para contribuir

Consulta `AGENTS.md`: toda funcionalidad nueva debe funcionar en web y en móvil, la UI va en `BibliotecaPersonal.Shared`, el acceso a datos desde la UI se hace mediante interfaces de cliente, y se mantiene la política de solo .NET LTS.

## Documentación

- `docs/Prompt Maestro v5.0 - Biblioteca Personal.md`: especificación vigente (multiplataforma).
- `docs/Prompt Maestro v4.0 - Biblioteca Personal.md`: especificación anterior (solo web).
- `docs/Decision-Multiplataforma.md`: decisión de modificar o rehacer la solución.