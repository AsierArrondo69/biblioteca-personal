# Biblioteca Personal

## Plataformas
- Aplicación multiplataforma: **Web (Blazor Web App, Blazor Server per-page)** y **móvil (.NET MAUI Blazor Hybrid, Android e iOS)**.
- La UI es compartida: vive en `BibliotecaPersonal.Shared` (Razor Class Library) y la consumen Web y MAUI.
- Toda petición de cambio debe funcionar en web y en móvil. Si algo solo aplica a una plataforma, se indica y se aísla detrás de una abstracción.

## Stack y arquitectura
- **Solo versiones LTS de .NET (actualmente .NET 10).** Prohibido .NET 11, versiones STS y paquetes preview/prerelease. Las skills o instrucciones que requieran otra versión (por ejemplo `add-aspire-to-blazor`, que exige .NET 11 y Aspire 17) no se aplican sin aprobación explícita. Solo se actualizará a la siguiente LTS cuando esté disponible y estable.
- SDK fijado en `global.json`; versiones de paquetes centralizadas en `Directory.Packages.props`.
- ASP.NET Core 10 / Blazor Server per-page. MudBlazor para los componentes de UI.
- Monolito modular: Web / Maui -> Shared -> Application -> Domain; Infrastructure implementa los contratos de Application y solo la referencian Web y API. MAUI nunca accede a la base de datos.
- Video games, music albums, and books are separate user-owned catalog entities.
- Proveedores de login externo: Microsoft y Google.

## Reglas para la UI compartida
- Todo componente, página o layout nuevo va en `BibliotecaPersonal.Shared`.
- Shared no puede depender de `HttpContext`, `DbContext`, `SignInManager` ni de servicios exclusivos del servidor.
- La UI accede a los datos solo mediante interfaces de cliente (por ejemplo `IJuegosClient`, `IDiscosClient`, `ILibrosClient`). Web las implementa sobre los servicios de Application; MAUI, con `HttpClient` contra la API.
- Toda funcionalidad nueva expone también su endpoint de API.
- Diseñar y probar para pantalla táctil móvil y escritorio (diseño responsivo, áreas seguras, teclado virtual).
- Las funciones específicas de plataforma (cámara/escáner ISBN, compartir, almacenamiento seguro) van detrás de abstracciones con implementación web y MAUI.
- No usar `localStorage` ni APIs del navegador directamente en Shared: usar abstracciones.

## Autenticación y seguridad
- Web: ASP.NET Core Identity con cookies y proveedores externos.
- Móvil: `WebAuthenticator` con el navegador del sistema; el servidor devuelve un código de un solo uso que la app canjea por access token y refresh token; tokens en `SecureStorage`.
- La API acepta cookie (web) y Bearer (móvil) con la misma política de autorización.
- `UserId` se obtiene siempre de las claims, nunca del cliente. Aislamiento total de datos por usuario.
- Sin secretos en el repositorio.

## API
- Minimal APIs agrupadas por recurso, DTOs como `sealed record`, `TypedResults`, `CancellationToken`, Problem Details y OpenAPI integrado (`AddOpenApi()`, sin Swashbuckle).
- Los índices únicos de base de datos son la fuente de verdad contra duplicados.

## Datos y operación
- EF Core con migraciones; nunca `EnsureCreated`.
- Preserve OpenTelemetry, Serilog, Health Checks, Aspire wiring y la PWA web.
- Aspire orquesta Web y API; MAUI no se orquesta con Aspire y recibe la URL de la API por configuración de entorno.
- Soporte offline: fuera del alcance actual (planificado para una versión futura).

## Estilo de código
- Uso de un tipo explícito en lugar de `var` al generar código.