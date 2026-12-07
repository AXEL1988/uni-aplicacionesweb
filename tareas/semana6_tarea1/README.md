# Semana 6 - Tarea 1: login simple con Angular y .NET

**Enunciado:** crear un login simple en Angular y .NET donde se **almacene el nombre del usuario en
localStorage** y se **valide su sesión desde el backend**.

**Solución:** se parte de la aplicación de médicos de la semana 5 y se agrega el manejo del nombre en
`localStorage`. En resumen:

- Al iniciar sesión, la API crea una **cookie de sesión HttpOnly** (`MedicosApp.Sesion`) y Angular guarda
  **solo el nombre del usuario** en `localStorage` (clave `medicosApp.nombreUsuario`), que se muestra en la barra superior.
- Al abrir o recargar la app, Angular **valida la sesión con el backend** (`GET /api/auth/sesion`):
  - **200** → la sesión es válida; se actualiza el nombre del `localStorage` con el que devuelve el servidor.
  - **401** → no hay sesión o expiró; se **borra** el `localStorage` y se muestra el login.
- El nombre del `localStorage` **nunca sirve para entrar**: si alguien lo escribe a mano desde la consola,
  el backend responde 401 y se borra. Por eso no se guarda la contraseña, el rol ni ningún token.
- **Logout** y **sesión expirada** borran la sesión del servidor, la cookie y el `localStorage`.
- Si se cierra sesión en una pestaña, las otras pestañas se enteran (evento `storage`) y validan con el backend.

| Qué | Dónde se guarda | ¿Lo puede leer JavaScript? | Para qué |
|-----|-----------------|----------------------------|----------|
| ID de sesión | Cookie `MedicosApp.Sesion` (HttpOnly, Secure, SameSite=Strict) | No | Demostrar al backend que hay sesión |
| Nombre del usuario | `localStorage` → `medicosApp.nombreUsuario` | Sí | Mostrarlo en pantalla |
| Token XSRF | Cookie `XSRF-TOKEN` + cabecera `X-XSRF-TOKEN` | Sí (a propósito) | Proteger POST/PUT/DELETE contra CSRF |

Archivos clave de esta semana: `medicos-web/src/app/core/sesion-local.service.ts` (localStorage),
`medicos-web/src/app/core/auth.service.ts` (sincroniza localStorage con el backend) y sus pruebas `*.spec.ts`.

## Stack

| Capa | Tecnología |
|------|------------|
| Frontend | **Angular 22** (componentes standalone, signals, formularios reactivos) + **Bootstrap 5** |
| Backend | **ASP.NET Core 10 Web API** con controllers, servicios e inyección de dependencias |
| Datos | **PostgreSQL 16** en Docker + **Entity Framework Core** (Npgsql), code first con migraciones |
| Seguridad | Autenticación por **cookie** (`MedicosApp.Sesion`), sesión guardada en el servidor, antiforgery (XSRF) |
| Pruebas | **xUnit** + `WebApplicationFactory` (18 pruebas de integración), **Vitest** en Angular (9 pruebas unitarias) y archivo **`.http`** |

## Entidades

| Entidad | Tabla | Atributos |
|---------|-------|-----------|
| Especialidad | `especialidades` | id, nombre, descripcion |
| Medico | `medicos` | id, nombres, apellidos, cedula, telefono, email, especialidad_id |
| Usuario | `usuarios` | id, nombre_usuario, nombre_completo, password_hash, rol, intentos_fallidos, bloqueado_hasta |

```
Especialidad 1 ── N Medico
```

La migración crea 5 especialidades, 3 médicos y 2 usuarios de ejemplo.

### Usuarios de prueba

| Usuario | Contraseña | Rol | Puede |
|---------|------------|-----|-------|
| `admin` | `Admin123!` | Admin | Ver la tabla y registrar médicos |
| `consulta` | `Consulta123!` | Consulta | Solo ver la tabla (si intenta registrar: **403**) |

En la base de datos solo se guarda el **hash** de la contraseña (PBKDF2 con `PasswordHasher` de ASP.NET Core).

## Cómo ejecutar

Requisitos: Docker, el SDK de .NET 10, Node.js 22+ y la herramienta de migraciones
(se instala una sola vez con `dotnet tool install --global dotnet-ef`).

### 1. Base de datos

```bash
cp .env.example .env          # y cambiar POSTGRES_PASSWORD por una clave propia
docker compose up -d
```

### 2. API .NET

La cadena de conexión **no está en el repositorio**: se guarda con *user-secrets* (queda fuera del
proyecto, en el perfil del usuario). Usar la misma clave que se puso en `.env`:

```bash
cd MedicosApi
dotnet user-secrets set "ConnectionStrings:Postgres" "Host=localhost;Port=5443;Database=medicos;Username=medicos;Password=LA_CLAVE_DEL_.env"
dotnet ef database update            # crea las tablas y los datos de ejemplo
dotnet dev-certs https               # una sola vez, crea el certificado HTTPS de desarrollo
dotnet run --launch-profile https    # https://localhost:7133
```

### 3. Frontend Angular (en otra terminal)

```bash
cd medicos-web
npm install
npm start                            # http://localhost:4200
```

Abrir **http://localhost:4200** e iniciar sesión con uno de los usuarios de prueba.

### 4. Pruebas

```bash
dotnet test        # API: desde la carpeta semana6_tarea1 (no necesita PostgreSQL: usa una BD en memoria)
cd medicos-web && npm test -- --watch=false   # Angular: pruebas del localStorage y de AuthService
```

Para probar la API a mano: `MedicosApi/MedicosApi.http` (VS Code con la extensión REST Client, Rider o Visual Studio).

Para borrar la base y empezar de cero: `docker compose down -v` (luego repetir `docker compose up -d` y `dotnet ef database update`).

## Variables de entorno y configuración

| Dónde | Variable | Para qué |
|-------|----------|----------|
| `.env` (no se sube) | `POSTGRES_USER`, `POSTGRES_PASSWORD` | Usuario y clave del contenedor PostgreSQL |
| user-secrets o variable de entorno `ConnectionStrings__Postgres` | `ConnectionStrings:Postgres` | Cadena de conexión de la API |
| `MedicosApi/appsettings.json` | `Sesion:MinutosExpiracion` (20) | Minutos de inactividad antes de que expire la sesión |
| `localStorage` del navegador | `medicosApp.nombreUsuario` | Nombre del usuario que se muestra en la barra (no da acceso) |
| `medicos-web/proxy.conf.json` | `target` | Dirección de la API a la que Angular reenvía `/api` |

## Cómo funciona

### Crear y seleccionar con Angular

| Acción | Angular | API | SQL que genera EF Core |
|--------|---------|-----|------------------------|
| Llenar la tabla | `MedicosLista` → `MedicosService.listar()` | `GET /api/medicos` | `SELECT ... FROM medicos JOIN especialidades` |
| Llenar el select | `MedicoNuevo` → `MedicosService.listarEspecialidades()` | `GET /api/especialidades` | `SELECT ... FROM especialidades` |
| Insertar | `MedicoNuevo` → `MedicosService.crear()` | `POST /api/medicos` | `INSERT INTO medicos ...` |

### Flujo de autenticación

```
Angular arranca ──GET /api/auth/xsrf──▶ cookie XSRF-TOKEN
               ──GET /api/auth/sesion─▶ 200 (ya tenía sesión) | 401 (no tiene)

Angular arranca ──▶ 200 → guarda/actualiza el nombre en localStorage | 401 → borra el localStorage

Login ──POST /api/auth/login + X-XSRF-TOKEN──▶ 200 + cookie MedicosApp.Sesion (HttpOnly) + XSRF-TOKEN nuevo
                                            │     └▶ Angular guarda el nombre en localStorage
                                            ├▶ 400 campos vacíos
                                            ├▶ 401 usuario o contraseña incorrectos
                                            └▶ 429 bloqueado (5 intentos fallidos → 5 minutos)

Rutas protegidas ──▶ authGuard / adminGuard en Angular  +  [Authorize] en la API (401 / 403)
Sesión expirada  ──▶ la API responde 401 → el interceptor limpia el estado y lleva a /login?motivo=expirada
Logout ──POST /api/auth/logout──▶ 204, borra la sesión del servidor y la cookie; Angular borra el localStorage
```

### Seguridad de la cookie y la sesión

| Medida | Dónde |
|--------|-------|
| Cookie con nombre `MedicosApp.Sesion`, **HttpOnly** (JavaScript no la lee), **Secure** (solo HTTPS), **SameSite=Strict** | `Program.cs` |
| La cookie solo lleva un **ID de sesión** cifrado; los datos de la sesión quedan en el servidor | `Security/MemoryCacheTicketStore.cs` |
| **Regeneración de sesión** tras el login: se descarta la sesión anterior y se crea un ID nuevo (evita fijación de sesión) | `AuthController.Login` |
| **Logout real**: la sesión se borra del servidor, una cookie copiada deja de servir | `AuthController.Logout` |
| **Expiración** por inactividad (20 min, deslizante) | `Program.cs` |
| **XSRF**: cookie `XSRF-TOKEN` + cabecera `X-XSRF-TOKEN` validada en todo POST/PUT/DELETE (400 si falta). El token se regenera tras login y logout | `Security/XsrfTokenService.cs`, `Security/ValidarXsrfFilter.cs`, `app.config.ts` |
| `withCredentials: true` en todas las peticiones | `core/api.interceptor.ts` |
| **Bloqueo por reintentos**: 5 intentos fallidos bloquean la cuenta 5 minutos (429 + `Retry-After`) | `Services/AuthService.cs` |
| Mismo mensaje si el usuario no existe o la contraseña es incorrecta (no revela usuarios) | `Services/AuthService.cs` |
| Sin secretos en el código: clave de la BD en `.env` / user-secrets | `compose.yml`, `Program.cs` |
| Solo redirecciones internas tras el login (`?volver=` no puede apuntar a otro sitio) | `paginas/login/login.ts` |

**¿Por qué un proxy?** Angular (`ng serve`) reenvía `/api` a la API mediante `proxy.conf.json`. Así el
navegador ve una sola dirección (`localhost:4200`), la cookie puede ser `SameSite=Strict` y no hace
falta abrir CORS. Chrome y Firefox aceptan cookies `Secure` en `http://localhost`.

### Códigos HTTP

| Código | Cuándo |
|--------|--------|
| 200 | Login correcto, listados, consulta de sesión |
| 201 | Médico creado |
| 204 | Token XSRF emitido, logout |
| 400 | Datos inválidos (con errores por campo), cédula repetida, token XSRF ausente o inválido |
| 401 | Credenciales incorrectas, sin sesión o sesión expirada |
| 403 | Usuario `consulta` intenta registrar un médico |
| 429 | Cuenta bloqueada por demasiados intentos |
| 500 | Error inesperado (JSON `ProblemDetails`, sin detalles internos) |

## Estructura

```
semana6_tarea1/
├── compose.yml                 # PostgreSQL (puerto 5443)
├── .env.example                # plantilla de variables (copiar a .env)
├── semana6_tarea1.slnx         # solución .NET (API + pruebas)
├── MedicosApi/                 # Web API .NET 10
│   ├── Controllers/            # AuthController, MedicosController, EspecialidadesController
│   ├── Services/               # AuthService (login y reintentos), MedicoService (seleccionar e insertar)
│   ├── Security/               # sesión en servidor, token XSRF y filtro que lo valida
│   ├── Dtos/                   # datos que entran y salen, con sus validaciones
│   ├── Models/                 # entidades Especialidad, Medico, Usuario
│   ├── Data/AppDbContext.cs    # contexto EF Core y datos de ejemplo
│   ├── Migrations/             # migración que crea las tablas
│   ├── MedicosApi.http         # colección de peticiones para probar a mano
│   └── Program.cs              # configuración: BD, DI, cookie, autorización, XSRF
├── MedicosApi.Tests/           # 18 pruebas de integración (xUnit)
└── medicos-web/                # Angular 22
    ├── proxy.conf.json         # /api → https://localhost:7133
    └── src/app/
        ├── core/               # AuthService (estado de sesión), SesionLocalService (localStorage),
        │                       # interceptor, guards, MedicosService, errores y pruebas *.spec.ts
        └── paginas/            # login, medicos-lista (tabla), medico-nuevo (formulario con select)
```

## Demo

<!-- Agregar aquí el GIF o el enlace al video de la demo, por ejemplo: ![Demo](docs/demo.gif) -->
Flujo sugerido para la demo (con DevTools abierto en **Application → Local Storage**):

1. Entrar sin sesión → redirige al login. Contraseña incorrecta → mensaje de error.
2. Login como `admin` → aparece `medicosApp.nombreUsuario` en Local Storage y el nombre en la barra.
3. Recargar la página → la sesión se valida con el backend y se mantiene.
4. Borrar la cookie `MedicosApp.Sesion` (Application → Cookies) y recargar → el backend responde 401,
   se borra el localStorage y vuelve al login, aunque el nombre estaba guardado.
5. Login de nuevo → cerrar sesión → el localStorage queda vacío.
