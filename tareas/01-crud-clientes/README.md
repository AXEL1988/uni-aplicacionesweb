# Tarea 1: CRUD de clientes

**Enunciado:** crear mediante C# el CRUD de la tabla `clientes` en un entorno web, con mínimo 10 campos.

## Stack

- ASP.NET Core 8 con **Razor Pages** (C#)
- **PostgreSQL 16** en Docker
- **Entity Framework Core** (Npgsql) con **code first**: la tabla se crea desde la clase `Cliente` mediante migraciones
- **Bootstrap 5** para el diseño y **jQuery** para la validación y el buscador

## Tabla `clientes`

| Campo | Tipo | Descripción |
|-------|------|-------------|
| id | integer (identity) | Clave primaria |
| cedula | varchar(10) | Única, 10 dígitos |
| nombres | varchar(100) | |
| apellidos | varchar(100) | |
| email | varchar(150) | |
| telefono | varchar(10) | |
| direccion | varchar(200) | |
| ciudad | varchar(80) | |
| fecha_nacimiento | date | |
| activo | boolean | Estado del cliente |
| fecha_registro | timestamp | La pone el sistema al crear |

## Cómo ejecutar

Requisitos: Docker, el SDK de .NET 8 y la herramienta de migraciones de EF Core
(se instala una sola vez con `dotnet tool install --global dotnet-ef --version 8.0.11`).

```bash
# 1. Levantar la base de datos (vacía)
docker compose up -d

# 2. Crear la tabla y los 3 clientes de ejemplo aplicando la migración
cd ClientesWeb
dotnet ef database update

# 3. Ejecutar la aplicación
dotnet run
```

Abrir http://localhost:5168

Para borrar la base y empezar de cero: `docker compose down -v` (luego repetir los pasos 1 y 2).

Si se cambia la clase `Cliente`, se genera una migración nueva y se aplica:

```bash
dotnet ef migrations add NombreDelCambio
dotnet ef database update
```

## Dónde está cada cosa

| Archivo | Qué hace |
|---------|----------|
| `docker-compose.yml` | Contenedor de PostgreSQL (puerto 5440) |
| `ClientesWeb/Models/Cliente.cs` | Entidad cliente: define las columnas y las validaciones |
| `ClientesWeb/Data/AppDbContext.cs` | Contexto de EF Core y clientes de ejemplo |
| `ClientesWeb/Migrations/` | Migración que crea la tabla `clientes` (generada por EF Core) |
| `ClientesWeb/Pages/Clientes/Index` | Listar y buscar |
| `ClientesWeb/Pages/Clientes/Crear` | Crear |
| `ClientesWeb/Pages/Clientes/Detalles` | Ver un cliente |
| `ClientesWeb/Pages/Clientes/Editar` | Actualizar |
| `ClientesWeb/Pages/Clientes/Eliminar` | Eliminar con confirmación |
