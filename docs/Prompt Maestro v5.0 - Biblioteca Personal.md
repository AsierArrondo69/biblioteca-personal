# PROMPT MAESTRO v5.0 - BIBLIOTECA PERSONAL (WEB + MÓVIL)

## 1. Visión del producto
Biblioteca Personal es una aplicación para organizar colecciones privadas de videojuegos, discos de música y libros. Cada persona puede catalogar sus ejemplares, registrar su estado de uso, buscar su colección y consultar sus datos desde una interfaz común con campos específicos por tipo, tanto en **web** como en **móvil (Android e iOS)**.

Objetivos:
- Reunir videojuegos, álbumes musicales y libros en una biblioteca personal.
- Ofrecer la misma experiencia y los mismos datos en web y móvil con una única base de código de UI.
- Evitar duplicados dentro de cada colección.
- Registrar propiedad, lista de deseos, préstamos y progreso de consumo.
- Mantener metadatos propios de cada medio sin perder las funciones existentes de videojuegos.
- Conservar la PWA web y la capacidad de despliegue en Azure.

## 2. Alcance
Incluye:
- Aplicación web (Blazor Web App) y aplicación móvil (.NET MAUI Blazor Hybrid) con UI compartida.
- API propia para el acceso a datos desde el móvil.
- Inicio de sesión externo con Microsoft y Google en web y móvil.
- CRUD completo de juegos, discos y libros.
- Búsqueda y filtros por tipo, título, creador, estado y propiedad.
- Imágenes de portada y carátulas mediante URL; dejar preparada la subida manual a Blob Storage.
- Datos específicos de videojuegos, álbumes y libros.
- Colecciones personales y gestión de franquicias/sagas para juegos.
- Funciones nativas mínimas en móvil: escáner de ISBN/código de barras y compartir, detrás de abstracciones.
- PWA, observabilidad, telemetría y health checks.

No incluye en el MVP:
- Modo offline y sincronización (planificado para V2; el diseño con interfaces de cliente debe permitirlo).
- IA generativa ni Machine Learning.
- Marketplace o funciones sociales.
- Importación masiva automática y sincronización externa desatendida.

## 3. Stack tecnológico
- **Política de versiones: solo LTS.** .NET 10 LTS y ASP.NET Core 10. Prohibido .NET 11, versiones STS y paquetes preview/prerelease. Se actualizará solo a la siguiente LTS cuando esté disponible y estable.
- SDK fijado en `global.json`; versiones centralizadas en `Directory.Build.props` y `Directory.Packages.props`.
- Blazor Web App (Blazor Server per-page) y MudBlazor.
- .NET MAUI Blazor Hybrid (`net10.0-android`, `net10.0-ios`).
- .NET Aspire en la versión ya usada por el proyecto, o la última estable compatible con .NET 10.
- Entity Framework Core con migraciones.
- SQLite para desarrollo local y Azure SQL Database como destino de producción.
- ASP.NET Core Identity con Microsoft y Google; tokens Bearer para el móvil.
- OpenTelemetry, Serilog, Application Insights y Azure Monitor.
- Azure Blob Storage para imágenes cuando se habilite la carga de archivos.
- GitHub Actions.

## 4. Arquitectura y nombres
Solución `BibliotecaPersonal.slnx` con proyectos:
- BibliotecaPersonal.AppHost
- BibliotecaPersonal.ServiceDefaults
- BibliotecaPersonal.Domain
- BibliotecaPersonal.Application
- BibliotecaPersonal.Infrastructure
- BibliotecaPersonal.Shared (Razor Class Library con la UI compartida)
- BibliotecaPersonal.Web (host web y API; puede existir un `BibliotecaPersonal.Api` separado si es más limpio)
- BibliotecaPersonal.Maui (app móvil)

Monolito modular: Web / Maui -> Shared -> Application -> Domain; Infrastructure implementa los contratos de Application y solo la referencian Web y API. MAUI nunca accede a la base de datos.

Reglas de arquitectura:
- Shared no depende de `HttpContext`, `DbContext`, `SignInManager` ni de servicios exclusivos del servidor.
- La UI accede a los datos solo mediante interfaces de cliente definidas en Application (por ejemplo `IJuegosClient`, `IDiscosClient`, `ILibrosClient`).
  - Web: implementación directa sobre los servicios de Application.
  - MAUI: implementación con `HttpClient` contra la API, con `IHttpClientFactory` y resiliencia.
- Toda funcionalidad nueva expone también su endpoint de API.
- Las funciones específicas de plataforma van detrás de abstracciones con implementación web y MAUI.
- Mantener Aspire, observabilidad y autenticación existentes. Aspire orquesta Web y API; MAUI recibe la URL de la API por configuración de entorno.
- No usar `EnsureCreated`; todos los cambios de esquema se entregan como migraciones EF Core.

## 5. Modelo de datos
`ApplicationUser` es propietario de los registros. Los medios se guardan en tablas separadas para mantener sus atributos y restricciones propios, con `UserId` obligatorio y borrado en cascada al eliminar al usuario.

Campos comunes de álbumes y libros:
- Id, Title, ExternalId, CoverUrl, Description, Status, Ownership, UserId.
- Índice único por usuario y proveedor para `ExternalId` cuando no sea nulo.

`Game` mantiene su modelo y relaciones actuales (sagas, géneros, plataformas y recomendaciones).

`MusicAlbum`:
- Artist, Label, Format, Country, TrackCount, ReleaseDate.
- Estados Planned, InProgress, Completed, Abandoned.

`Book`:
- Author, Isbn, Publisher, Language, PageCount, PublicationDate.
- Índices únicos por usuario para ISBN y ExternalId, cuando tengan valor; normalizar ISBN quitando espacios y guiones antes de guardar.
- Estados Planned, InProgress, Completed, Abandoned.

Propiedad para álbumes y libros: Owned, Wishlist, Borrowed. Los registros y operaciones de lectura/escritura deben quedar aislados por `UserId`.

## 6. API
- Minimal APIs agrupadas por recurso: juegos, discos, libros, sagas y colecciones, con búsqueda y filtros.
- DTOs como `sealed record`, `TypedResults`, `CancellationToken` en todos los endpoints, Problem Details (RFC 7807) y OpenAPI integrado (`AddOpenApi()`, sin Swashbuckle).
- Fechas con `DateTimeOffset` y enums serializados como cadenas.
- No exponer entidades de dominio directamente.
- `UserId` siempre desde las claims. No revelar elementos de otros usuarios mediante consultas por identificador.
- Autenticación dual: cookie (web) y Bearer (móvil) con la misma política de autorización.

## 7. Integraciones de catálogo
- Juegos: IGDB y RAWG.
- Música: MusicBrainz; Discogs es una integración opcional, con sus credenciales y límites de uso documentados.
- Libros: Google Books y Open Library.

Las integraciones externas son opcionales: el alta manual debe funcionar sin claves API. No guardar secretos en el repositorio. Registrar identificadores externos junto con el proveedor para evitar colisiones entre fuentes.

## 8. Interfaz
- Inicio con acceso claro a videojuegos, música y libros; no mostrar estadísticas ficticias.
- Biblioteca de videojuegos, conservando el flujo existente.
- Listado de discos con búsqueda por título/artista y acciones de alta, edición y eliminación.
- Listado de libros con búsqueda por título/autor/ISBN y acciones de alta, edición y eliminación.
- Formularios con datos específicos de cada tipo, propiedad, estado y portada.
- Diseño responsivo para móvil y escritorio: navegación táctil, áreas seguras, teclado virtual y mensajes claros de validación/errores.
- Escáner de ISBN con la cámara en móvil; en web, entrada manual como alternativa.
- Todas las vistas deben mostrar exclusivamente elementos del usuario autenticado (o los datos de demostración únicamente en Development).

## 9. Autenticación y seguridad
- Web: ASP.NET Core Identity con cookies y proveedores Microsoft y Google. Las páginas de Identity son SSR estático.
- Móvil: `WebAuthenticator` con el navegador del sistema (nunca WebView embebido). El servidor completa el login externo y devuelve al esquema personalizado de la app un código de un solo uso, que se canjea por access token y refresh token.
- Tokens en `SecureStorage`, renovación con refresh token y cierre de sesión que revoca el token.
- Documentar los redirect URIs de Google y Microsoft para web y móvil. Sin secretos en el repositorio.
- Aplicar índices únicos en base de datos además de validación en Application/Infrastructure.
- Los ISBN se normalizan antes de validar y persistir.
- Nunca confiar en un `UserId` enviado desde la interfaz.

## 10. Observabilidad y operación
- Preservar Aspire Dashboard, OpenTelemetry, Serilog, Health Checks y Application Insights.
- Registrar fallos de búsquedas, persistencia, autenticación e integraciones; no registrar secretos ni datos sensibles.
- En desarrollo, aplicar migraciones mediante `Database.MigrateAsync` y semillar datos demostrativos idempotentes.
- Mantener PWA y CI/CD: Web/API (Restore, Build, Test, Publish, Deploy) y MAUI (build de Android; iOS si hay runner macOS). Fijar la versión del workload MAUI.

## 11. Pruebas
- Unitarias de reglas de duplicados y normalización de ISBN.
- Pruebas de servicios para alta, consulta, actualización y borrado de juegos, álbumes y libros.
- Pruebas de la API: autorización, aislamiento por usuario, duplicados y códigos de estado.
- Pruebas de los clientes HTTP de MAUI con mocks.
- Verificar restricciones de índices.
- Pruebas de integración de migraciones y persistencia SQLite.
- Pruebas de componentes de Shared si el repositorio tiene convención.

## 12. Historias de usuario
- Como usuario quiero catalogar videojuegos, discos y libros en un mismo sitio.
- Como usuario quiero usar la aplicación en el móvil y en la web con mis mismos datos.
- Como usuario quiero buscar por título y por creador (desarrollador, artista o autor).
- Como usuario quiero registrar formato/estado/propiedad según el tipo de elemento.
- Como usuario quiero editar y eliminar los elementos de mi colección.
- Como usuario quiero guardar ISBN, escanearlo con la cámara del móvil y evitar duplicar libros.
- Como usuario quiero conservar mis juegos, sagas, plataformas y progreso existentes.
- Como usuario quiero iniciar sesión con Microsoft o Google tanto en web como en móvil.

## 13. Roadmap
V1: CRUD de los tres tipos, búsqueda, filtros, datos por usuario, migraciones, PWA, API y app móvil MAUI.
V2: modo offline y sincronización, importaciones masivas, estadísticas y sincronización opcional con catálogos externos.
V3: reconocimiento asistido, recomendaciones ampliadas y funciones sociales tras evaluar privacidad y seguridad.
Actualización de versión: solo a la siguiente LTS de .NET cuando esté disponible y estable.

## Instrucción para GitHub Copilot
Antes de generar código:
1. Resume el cambio y enumera los archivos afectados.
2. Mantén código compilable y sigue el monolito modular.
3. Toda funcionalidad debe funcionar en web y en móvil: la UI va en `BibliotecaPersonal.Shared`, el acceso a datos mediante interfaces de cliente y con endpoint de API.
4. Mantén solo versiones LTS de .NET (actualmente .NET 10); no uses .NET 11, STS ni paquetes preview. Si una skill o instrucción lo exige, prevalece esta política.
5. Añade migraciones EF Core; nunca uses EnsureCreated.
6. Conserva los flujos existentes de videojuegos y autenticación.
7. Aísla todos los datos por usuario (UserId desde claims) y valida duplicados en la base de datos.
8. Preserva Aspire, OpenTelemetry, Serilog y Health Checks.
9. Usa tipos explícitos en lugar de `var`.
10. Prioriza el MVP y evita integrar servicios externos sin necesidad ni credenciales configuradas.
