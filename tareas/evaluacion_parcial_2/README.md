# Evaluación Parcial 2: Sistema de Gestión de Música

**Enunciado:** diseñar un sistema usando .NET o PHP para gestionar álbumes y artistas, incluyendo las
relaciones entre ellos. Tablas: `Albumes` (album_id, titulo, genero, año_lanzamiento, discografica),
`Artistas` (artista_id, nombre, apellido, fecha_nacimiento, nacionalidad).

## Stack

- ASP.NET Core 10 con **Razor Pages** (C#)
- **PostgreSQL 16** en Docker (`compose.yml`)
- **Entity Framework Core** (Npgsql) con **code first** y migraciones
- **Scaffolding** con `dotnet aspnet-codegenerator` para generar las páginas CRUD
- **Bootstrap 5** (el que trae la plantilla)

## Tablas

| Tabla | Columnas |
|-------|----------|
| `albumes` | album_id, titulo, genero, año_lanzamiento, discografica |
| `artistas` | artista_id, nombre, apellido, fecha_nacimiento, nacionalidad |
| `album_artistas` | album_artista_id, album_id, artista_id, rol |

## Relación entre álbumes y artistas

```
albumes 1 ── N album_artistas N ── 1 artistas
```

La relación es **muchos a muchos**:

- Un **álbum** puede tener varios artistas (por ejemplo, un artista principal y otro invitado).
- Un **artista** puede participar en varios álbumes.

Como una relación muchos a muchos no se puede guardar con una sola clave foránea, se usa la tabla
intermedia **`album_artistas`**. Cada fila dice "este artista participa en este álbum" y con qué
**rol** (Principal, Invitado, Productor, ...). Reglas:

- `album_id` y `artista_id` son claves foráneas con **borrado en cascada**: si se elimina un álbum o un
  artista, se eliminan también sus filas de `album_artistas` (la página de eliminar avisa cuántas).
- Hay un **índice único** sobre (`album_id`, `artista_id`): un mismo artista no puede repetirse en el
  mismo álbum. La página de crear/editar lo valida y muestra el mensaje antes de llegar a la base.

En la aplicación la relación se ve en:

- El listado de **Álbumes** muestra sus artistas, y el de **Artistas** sus álbumes.
- El **detalle de un álbum** lista sus artistas con su rol (y enlaza al detalle de cada artista), y el
  **detalle de un artista** lista sus álbumes.
- **Álbumes y artistas** es el CRUD de la tabla intermedia, con listas desplegables para elegir el
  álbum (por título) y el artista (por nombre completo).

## Cómo ejecutar

Requisitos: Docker, el SDK de .NET 10 y la herramienta de migraciones
(se instala una sola vez con `dotnet tool install --global dotnet-ef`).

```bash
# 1. Levantar la base de datos (vacía)
docker compose up -d

# 2. Crear las tablas y los datos de ejemplo aplicando la migración
cd MusicaWeb
dotnet ef database update

# 3. Ejecutar la aplicación
dotnet run
```

Abrir http://localhost:5214

Para borrar la base y empezar de cero: `docker compose down -v` (luego repetir los pasos 1 y 2).

La migración carga datos de ejemplo: 5 artistas, 5 álbumes y 6 relaciones (el álbum
"Un Día Normal" tiene a Juanes como artista principal y a Gustavo Cerati como invitado).

## Cómo se hizo el scaffolding

1. Se escribieron a mano las clases de `Models/` y el `AppDbContext`.
2. Se instaló el generador (una sola vez):

   ```bash
   dotnet tool install --global dotnet-aspnet-codegenerator
   dotnet add package Microsoft.VisualStudio.Web.CodeGeneration.Design
   ```

3. Se generaron las páginas CRUD de cada tabla (Index, Create, Edit, Details, Delete):

   ```bash
   dotnet aspnet-codegenerator razorpage -m Album        -dc MusicaWeb.Data.AppDbContext -udl -outDir Pages/Albumes       --referenceScriptLibraries --databaseProvider postgres
   dotnet aspnet-codegenerator razorpage -m Artista      -dc MusicaWeb.Data.AppDbContext -udl -outDir Pages/Artistas      --referenceScriptLibraries --databaseProvider postgres
   dotnet aspnet-codegenerator razorpage -m AlbumArtista -dc MusicaWeb.Data.AppDbContext -udl -outDir Pages/AlbumArtistas --referenceScriptLibraries --databaseProvider postgres
   ```

4. Se creó y aplicó la migración:

   ```bash
   dotnet ef migrations add CrearTablas
   dotnet ef database update
   ```

Después del scaffolding se hicieron estos cambios a mano:

- Se tradujeron los textos de las páginas al español y se agregó el menú.
- Las listas desplegables y las tablas muestran el **título** del álbum y el **nombre completo** del
  artista (el generador ponía la discográfica y el apellido).
- Las páginas de detalle, listado y eliminación cargan la relación (`Include`/`ThenInclude`) para
  mostrar los álbumes de cada artista y los artistas de cada álbum.
- En crear/editar de la relación se valida que el artista no esté ya en el álbum y se vuelven a llenar
  las listas desplegables cuando hay un error de validación.
- La página de inicio muestra cuántos álbumes, artistas y relaciones hay.

## Dónde está cada cosa

| Archivo | Qué hace |
|---------|----------|
| `compose.yml` | Contenedor de PostgreSQL (puerto 5444) |
| `MusicaWeb/Models/Album.cs` | Tabla `albumes` con sus columnas y validaciones |
| `MusicaWeb/Models/Artista.cs` | Tabla `artistas` con sus columnas y validaciones |
| `MusicaWeb/Models/AlbumArtista.cs` | Tabla intermedia `album_artistas` (relación muchos a muchos) |
| `MusicaWeb/Data/AppDbContext.cs` | Contexto de EF Core: relaciones, índice único y datos de ejemplo |
| `MusicaWeb/Migrations/` | Migración que crea las 3 tablas (generada por EF Core) |
| `MusicaWeb/Pages/Albumes/`, `Artistas/`, `AlbumArtistas/` | Páginas CRUD generadas con scaffolding |
