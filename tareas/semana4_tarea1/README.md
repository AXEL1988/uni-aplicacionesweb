# Semana 4 - Tarea 1: sistema con scaffolding

**Enunciado:** en base al ejercicio trabajado en clase (ciudades y provincias), crear un sistema que use
**scaffolding**. La base de datos debe tener un máximo de 5 entidades, cada una con 5 atributos, y las
entidades deben estar relacionadas entre sí.

**Tema elegido:** campeonatos de fútbol.

## Stack

- ASP.NET Core 10 con **Razor Pages** (C#)
- **PostgreSQL 16** en Docker (`compose.yml`)
- **Entity Framework Core** (Npgsql) con **code first** y migraciones
- **Scaffolding** con `dotnet aspnet-codegenerator` para generar las páginas CRUD
- **Bootstrap 5** (el que trae la plantilla)

## Entidades (5 entidades, 5 atributos cada una)

| Entidad | Tabla | Atributos |
|---------|-------|-----------|
| Campeonato | `campeonatos` | id, nombre, sede, fecha_inicio, fecha_fin |
| Categoria | `categorias` | id, nombre, edad_minima, edad_maxima, campeonato_id |
| Jugador | `jugadores` | id, nombre, posicion, fecha_nacimiento, categoria_id |
| Arbitro | `arbitros` | id, nombre, cedula, telefono, anios_experiencia |
| Resultado | `resultados` | id, fecha_partido, goles, jugador_id, arbitro_id |

## Relaciones

```
Campeonato 1 ── N Categoria 1 ── N Jugador 1 ── N Resultado N ── 1 Arbitro
```

- Un **campeonato** tiene muchas **categorías**.
- Una **categoría** tiene muchos **jugadores**.
- Un **jugador** tiene muchos **resultados** (los goles que hizo en cada partido).
- Un **árbitro** dirige muchos partidos, por eso aparece en muchos **resultados**.

## Cómo ejecutar

Requisitos: Docker, el SDK de .NET 10 y la herramienta de migraciones
(se instala una sola vez con `dotnet tool install --global dotnet-ef`).

```bash
# 1. Levantar la base de datos (vacía)
docker compose up -d

# 2. Crear las tablas y los datos de ejemplo aplicando la migración
cd FutbolWeb
dotnet ef database update

# 3. Ejecutar la aplicación
dotnet run
```

Abrir http://localhost:5184

Para borrar la base y empezar de cero: `docker compose down -v` (luego repetir los pasos 1 y 2).

## Cómo se hizo el scaffolding

1. Se escribieron a mano las clases de `Models/` y el `AppDbContext`.
2. Se instaló el generador (una sola vez):

   ```bash
   dotnet tool install --global dotnet-aspnet-codegenerator
   dotnet add package Microsoft.VisualStudio.Web.CodeGeneration.Design
   ```

3. Se generaron las páginas CRUD de cada entidad (Index, Create, Edit, Details, Delete):

   ```bash
   dotnet aspnet-codegenerator razorpage -m Campeonato -dc FutbolWeb.Data.AppDbContext -udl -outDir Pages/Campeonatos --referenceScriptLibraries --databaseProvider postgres
   dotnet aspnet-codegenerator razorpage -m Categoria  -dc FutbolWeb.Data.AppDbContext -udl -outDir Pages/Categorias  --referenceScriptLibraries --databaseProvider postgres
   dotnet aspnet-codegenerator razorpage -m Jugador    -dc FutbolWeb.Data.AppDbContext -udl -outDir Pages/Jugadores   --referenceScriptLibraries --databaseProvider postgres
   dotnet aspnet-codegenerator razorpage -m Arbitro    -dc FutbolWeb.Data.AppDbContext -udl -outDir Pages/Arbitros    --referenceScriptLibraries --databaseProvider postgres
   dotnet aspnet-codegenerator razorpage -m Resultado  -dc FutbolWeb.Data.AppDbContext -udl -outDir Pages/Resultados  --referenceScriptLibraries --databaseProvider postgres
   ```

4. Se creó y aplicó la migración:

   ```bash
   dotnet ef migrations add CrearTablas
   dotnet ef database update
   ```

Después del scaffolding sólo se tradujeron los textos de las páginas al español, se cambió la lista de
árbitros para que muestre el nombre en vez de la cédula y se agregó el menú.

## Dónde está cada cosa

| Archivo | Qué hace |
|---------|----------|
| `compose.yml` | Contenedor de PostgreSQL (puerto 5441) |
| `FutbolWeb/Models/` | Las 5 entidades con sus columnas, validaciones y relaciones |
| `FutbolWeb/Data/AppDbContext.cs` | Contexto de EF Core y datos de ejemplo |
| `FutbolWeb/Migrations/` | Migración que crea las 5 tablas (generada por EF Core) |
| `FutbolWeb/Pages/<Entidad>/` | Páginas CRUD generadas con scaffolding |
