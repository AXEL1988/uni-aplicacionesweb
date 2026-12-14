# Semana 7 - Tarea 1: impresión de una factura en PDF

**Enunciado:** generar la impresión de una factura en formato **PDF** desde un botón, usando datos
**mock** para los módulos de clientes y productos.

**Solución:** Angular arma la factura (cliente + productos + cantidades) y, al dar clic en
**"Generar factura PDF"**, la API .NET calcula los totales y devuelve el archivo PDF, que se
**descarga** y además se muestra en una **vista previa** dentro de la página.

## Demo

![Demo: elegir cliente y productos, generar el PDF y verlo en la vista previa](docs/demo.gif)

PDF generado:

![Factura de ejemplo](docs/factura-ejemplo.png)

## Librería elegida: QuestPDF

| Opción | Dónde corre | Por qué sí / por qué no |
|--------|-------------|-------------------------|
| **QuestPDF** ✅ | Backend .NET | API fluida en C# (filas, columnas, tablas), paginación y "Página X de Y" automáticos, la más usada en .NET (+48 M descargas). Licencia **Community** gratuita para uso académico y empresas con ingresos < 1 M USD |
| jsPDF / pdfmake | Navegador | Funcionan, pero la factura se calcularía en el navegador: el usuario podría alterar precios o totales antes de imprimir |
| iText 7 | Backend .NET | Licencia AGPL: obliga a publicar el código o pagar licencia comercial |
| PdfSharp / MigraDoc | Backend .NET | MIT, pero API más antigua y de bajo nivel para tablas |

Se genera en el **backend** porque una factura es un documento oficial: los precios, el IVA y el número
salen del servidor, nunca del navegador. Angular solo envía **IDs y cantidades**.

## Stack

| Capa | Tecnología |
|------|------------|
| Frontend | **Angular 22** (componente standalone, signals) + **Bootstrap 5** |
| Backend | **ASP.NET Core 10 Web API** con controllers, servicios e inyección de dependencias |
| PDF | **QuestPDF 2026.9** |
| Datos | **Mock en memoria** (`Data/DatosMock.cs`): 5 clientes y 7 productos. Sin base de datos |
| Pruebas | **xUnit** + `WebApplicationFactory` (14 pruebas), **Vitest** en Angular (2 pruebas) y archivo **`.http`** |

## Cómo ejecutar

Requisitos: SDK de .NET 10 y Node.js 22+. **No necesita Docker ni PostgreSQL.**

```bash
# 1. API (https://localhost:7136)
cd FacturasApi
dotnet dev-certs https               # una sola vez
dotnet run --launch-profile https

# 2. Angular, en otra terminal (http://localhost:4200)
cd facturas-web
npm install
npm start
```

Abrir **http://localhost:4200** → **Cargar ejemplo** → **Generar factura PDF**.

### Pruebas

```bash
dotnet test                                    # API: desde la carpeta semana7_tarea1
cd facturas-web && npm test -- --watch=false   # Angular: cálculo de totales
```

Para probar la API a mano: `FacturasApi/FacturasApi.http`.

## Endpoints

| Método | Ruta | Respuesta |
|--------|------|-----------|
| GET | `/api/clientes` | 200 con los clientes mock |
| GET | `/api/productos` | 200 con los productos mock |
| GET | `/api/facturas/configuracion` | 200 con el % de IVA (para la vista previa) |
| POST | `/api/facturas/pdf` | **200 `application/pdf`** con `Content-Disposition: attachment; filename=factura-001-001-000000001.pdf` · **400** si el cliente/producto no existe, no hay productos o la cantidad no está entre 1 y 1000 |

Cuerpo del POST:

```json
{
  "clienteId": 2,
  "items": [ { "productoId": 1, "cantidad": 2 }, { "productoId": 6, "cantidad": 1 } ],
  "observaciones": "Pago a 30 días"
}
```

## Cómo funciona

```
Angular                                       API .NET
───────                                       ────────
GET /api/clientes, /api/productos ──────────▶ ClienteRepositoryMock / ProductoRepositoryMock
Usuario elige cliente y productos
Clic "Generar factura PDF"
POST /api/facturas/pdf (IDs + cantidades) ──▶ FacturaService.Construir()
                                                ├ busca cliente y productos (mock)
                                                ├ subtotal 15 %, subtotal 0 %, IVA, total
                                                └ número 001-001-000000001 (secuencial)
                                              FacturaPdfService → FacturaDocumento (QuestPDF)
◀──────────── 200 application/pdf (bytes) ────┘
responseType: 'blob' → URL.createObjectURL()
  ├ <a download> → descarga el archivo
  └ <iframe> → vista previa en la página
```

| Pieza | Archivo |
|-------|---------|
| Datos mock | `FacturasApi/Data/DatosMock.cs` |
| Repositorios (interfaz + implementación mock; para usar BD solo se cambia el registro en `Program.cs`) | `FacturasApi/Services/Repositorios.cs` |
| Cálculo de la factura | `FacturasApi/Services/FacturaService.cs` |
| Diseño del PDF (encabezado, datos del cliente, detalle, totales, pie con número de página) | `FacturasApi/Pdf/FacturaDocumento.cs` |
| Datos del emisor, % IVA, establecimiento y punto de emisión | `FacturasApi/appsettings.json` |
| Pantalla y botón | `facturas-web/src/app/paginas/factura-nueva/` |
| Llamada a la API que recibe el PDF como `Blob` | `facturas-web/src/app/core/facturas.service.ts` |

**Reglas de cálculo:** cada línea se redondea a 2 decimales; el IVA (15 %, configurable) se calcula
sobre la suma de las líneas gravadas, no línea por línea, para evitar diferencias de centavos. Si un
producto se agrega dos veces se suman las cantidades en una sola línea.

**Licencia de QuestPDF:** se declara en `Program.cs` con `QuestPDF.Settings.License = LicenseType.Community;`.

## Estructura

```
semana7_tarea1/
├── semana7_tarea1.sln
├── FacturasApi/               # Web API .NET 10
│   ├── Controllers/           # CatalogosController (clientes, productos), FacturasController (PDF)
│   ├── Data/DatosMock.cs      # clientes y productos de ejemplo
│   ├── Dtos/                  # petición para generar la factura, con validaciones
│   ├── Models/                # Cliente, Producto, Factura, Empresa
│   ├── Pdf/                   # FacturaDocumento (diseño QuestPDF) y FacturaPdfService
│   ├── Services/              # repositorios mock y FacturaService (cálculos)
│   └── FacturasApi.http
├── FacturasApi.Tests/         # 14 pruebas (unitarias del cálculo + integración HTTP)
└── facturas-web/              # Angular 22
    ├── proxy.conf.json        # /api → https://localhost:7136
    └── src/app/
        ├── core/              # FacturasService, modelos, totales (+ spec), errores
        └── paginas/factura-nueva/
```
