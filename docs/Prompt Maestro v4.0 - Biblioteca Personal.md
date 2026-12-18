# PROMPT MAESTRO v4.1 - BIBLIOTECA PERSONAL

## 1. Visión del producto
Biblioteca Personal es una aplicación para organizar colecciones privadas de videojuegos, discos de música y libros. Cada persona puede catalogar sus ejemplares, registrar su estado de uso, buscar su colección y consultar sus datos desde una interfaz común con campos específicos por tipo.

Objetivos:
- Reunir videojuegos, álbumes musicales y libros en una biblioteca personal.
- Evitar duplicados dentro de cada colección.
- Registrar propiedad, lista de deseos, préstamos y progreso de consumo.
- Mantener metadatos propios de cada medio sin perder las funciones existentes de videojuegos.
- Funcionar como PWA y conservar la capacidad de despliegue en Azure.

## 2. Alcance
Incluye:
- Inicio de sesión externo con Microsoft y Google.
- CRUD completo de juegos, discos y libros.
- Búsqueda y filtros por tipo, título, creador, estado y propiedad.
- Imágenes de portada y carátulas mediante URL; dejar preparada la subida manual a Blob Storage.
- Datos específicos de videojuegos, álbumes y libros.
- Colecciones personales y gestión de franquicias/sagas para juegos.
- PWA, observabilidad, telemetría y health checks.

No incluye en el MVP:
- IA generativa ni Machine Learning.
- Marketplace o funciones sociales.
- Importación masiva automática y sincronización externa desatendida.

## 3. Stack tecnológico
- .NET 10 LTS y ASP.NET Core 10.
- Blazor Web App y MudBlazor.
- .NET Aspire.
- Entity Framework Core con migraciones.
- SQL Server LocalDB para desarrollo local en Windows y Azure SQL Database para producción.
- ASP.NET Core Identity con Microsoft y Google.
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
- BibliotecaPersonal.Web

Monolito modular: Web -> Application -> Domain; Infrastructure implementa los contratos de Application. Mantener Aspire, observabilidad y autenticación existentes. No usar `EnsureCreated`; todos los cambios de esquema deben entregarse como migraciones EF Core. Las migraciones se generan para SQL Server y son válidas tanto para LocalDB como para Azure SQL.

## 5. Modelo de datos
`ApplicationUser` es propietario de los registros. Los medios se guardan en tablas separadas para mantener sus atributos y restricciones propios, con `UserId` obligatorio y borrado en cascada al eliminar al usuario.

Campos comunes de álbumes y libros:
- Id, Title, ExternalId, CoverUrl, Description, Status, Ownership, UserId.
- Índice único por usuario y proveedor para `ExternalId` cuando no sea nulo.
- Los índices únicos sobre columnas opcionales (`ISBN`, `ExternalId`) deben ser filtrados con `IS NOT NULL`, por el comportamiento de los `NULL` en SQL Server.

`Game` mantiene su modelo y relaciones actuales (sagas, géneros, plataformas y recomendaciones).

`MusicAlbum`:
- Artist, Label, Format, Country, TrackCount, ReleaseDate.
- Estados Planned, InProgress, Completed, Abandoned.

`Book`:
- Author, Isbn, Publisher, Language, PageCount, PublicationDate.
- Índices únicos por usuario para ISBN y ExternalId, cuando tengan valor; normalizar ISBN quitando espacios y guiones antes de guardar.
- Estados Planned, InProgress, Completed, Abandoned.

Propiedad para álbumes y libros: Owned, Wishlist, Borrowed. Los registros y operaciones de lectura/escritura deben quedar aislados por `UserId`.

## 6. Integraciones de catálogo
- Juegos: IGDB y RAWG.
- Música: MusicBrainz; Discogs es una integración opcional, con sus credenciales y límites de uso documentados.
- Libros: Google Books y Open Library.

Las integraciones externas son opcionales: el alta manual debe funcionar sin claves API. No guardar secretos en el repositorio. Registrar identificadores externos junto con el proveedor para evitar colisiones entre fuentes.

## 7. Interfaz
- Inicio con acceso claro a videojuegos, música y libros; no mostrar estadísticas ficticias.
- Biblioteca de videojuegos, conservando el flujo existente.
- Listado de discos con búsqueda por título/artista y acciones de alta, edición y eliminación.
- Listado de libros con búsqueda por título/autor/ISBN y acciones de alta, edición y eliminación.
- Formularios con datos específicos de cada tipo, propiedad, estado y portada.
- Diseño adaptable a móvil y escritorio; navegación consistente y mensajes claros de validación/errores.
- Todas las vistas deben mostrar exclusivamente elementos del usuario autenticado (o los datos de demostración únicamente en Development).

## 8. Prevención de duplicados y seguridad
- Aplicar índices únicos en base de datos además de validación en Application/Infrastructure.
- Los ISBN se normalizan antes de validar y persistir.
- Nunca confiar en un `UserId` enviado desde la interfaz: obtenerlo de las claims o del contexto autenticado.
- No revelar elementos de otros usuarios mediante consultas por identificador.

## 9. Observabilidad y operación
- Preservar Aspire Dashboard, OpenTelemetry, Serilog, Health Checks y Application Insights.
- Registrar fallos de búsquedas, persistencia, autenticación e integraciones; no registrar secretos ni datos sensibles.
- En desarrollo con SQL Server LocalDB, aplicar migraciones mediante `Database.MigrateAsync` y semillar datos demostrativos idempotentes.
- Mantener PWA y CI/CD: Restore, Build, Test, Publish, Deploy.

## 10. Pruebas
- Unitarias de reglas de duplicados y normalización de ISBN.
- Pruebas de servicios para alta, consulta, actualización y borrado de juegos, álbumes y libros.
- Verificar aislamiento por usuario y restricciones de índices.
- Pruebas de integración de migraciones y persistencia SQL Server LocalDB; omitirlas con un motivo claro si LocalDB no está disponible.

## 11. Historias de usuario
- Como usuario quiero catalogar videojuegos, discos y libros en un mismo sitio.
- Como usuario quiero buscar por título y por creador (desarrollador, artista o autor).
- Como usuario quiero registrar formato/estado/propiedad según el tipo de elemento.
- Como usuario quiero editar y eliminar los elementos de mi colección.
- Como usuario quiero guardar ISBN y evitar duplicar libros.
- Como usuario quiero conservar mis juegos, sagas, plataformas y progreso existentes.

## 12. Roadmap
V1: CRUD de los tres tipos, búsqueda, filtros, datos por usuario, migraciones y PWA.
V2: importaciones masivas, estadísticas y sincronización opcional con catálogos externos.
V3: reconocimiento asistido, recomendaciones ampliadas y funciones sociales tras evaluar privacidad y seguridad.

## Instrucción para GitHub Copilot
Antes de generar código:
1. Resume el cambio y enumera los archivos afectados.
2. Mantén código compilable y sigue el monolito modular.
3. Añade migraciones EF Core; nunca uses EnsureCreated.
4. Conserva los flujos existentes de videojuegos y autenticación.
5. Aísla todos los datos por usuario y valida duplicados en la base de datos.
6. Preserva Aspire, OpenTelemetry, Serilog y Health Checks.
7. En desarrollo se usa SQL Server LocalDB; los índices únicos de columnas anulables deben ser filtrados.
8. Prioriza el MVP y evita integrar servicios externos sin necesidad ni credenciales configuradas.

## Historial de cambios
- v4.1: sustituye SQLite por SQL Server LocalDB en desarrollo y añade índices filtrados para columnas opcionales.
