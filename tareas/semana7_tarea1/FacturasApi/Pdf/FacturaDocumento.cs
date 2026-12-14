using System.Globalization;
using FacturasApi.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace FacturasApi.Pdf;

// Diseño del PDF de la factura con QuestPDF (API fluida: encabezado, contenido y pie de página).
public class FacturaDocumento : IDocument
{
    private static readonly CultureInfo Cultura = CultureInfo.GetCultureInfo("es-EC");
    private const string ColorPrincipal = "#1F4E79";

    private readonly Factura _factura;

    public FacturaDocumento(Factura factura)
    {
        _factura = factura;
    }

    public DocumentMetadata GetMetadata() => new()
    {
        Title = $"Factura {_factura.Numero}",
        Author = _factura.Emisor.Nombre,
        Subject = $"Factura para {_factura.Cliente.RazonSocial}",
    };

    public void Compose(IDocumentContainer container)
    {
        container.Page(page =>
        {
            page.Size(PageSizes.A4);
            page.Margin(36);
            page.DefaultTextStyle(t => t.FontSize(10));

            page.Header().Element(Encabezado);
            page.Content().Element(Contenido);
            page.Footer().AlignCenter().Text(t =>
            {
                t.DefaultTextStyle(s => s.FontSize(8).FontColor(Colors.Grey.Darken1));
                t.Span("Documento generado con datos de prueba (mock) · Página ");
                t.CurrentPageNumber();
                t.Span(" de ");
                t.TotalPages();
            });
        });
    }

    private void Encabezado(IContainer container)
    {
        var emisor = _factura.Emisor;

        container.PaddingBottom(15).Row(row =>
        {
            row.RelativeItem().Column(col =>
            {
                col.Item().Text(emisor.Nombre).FontSize(18).Bold().FontColor(ColorPrincipal);
                col.Item().Text($"RUC: {emisor.Ruc}");
                col.Item().Text(emisor.Direccion);
                col.Item().Text($"Tel.: {emisor.Telefono} · {emisor.Email}");
            });

            row.ConstantItem(190).Border(1).BorderColor(ColorPrincipal).Padding(8).Column(col =>
            {
                col.Item().AlignCenter().Text("FACTURA").FontSize(16).Bold().FontColor(ColorPrincipal);
                col.Item().AlignCenter().Text($"N° {_factura.Numero}").SemiBold();
                col.Item().PaddingTop(4).AlignCenter()
                    .Text($"Fecha: {_factura.Fecha.ToString("dd/MM/yyyy HH:mm", Cultura)}");
            });
        });
    }

    private void Contenido(IContainer container)
    {
        container.Column(col =>
        {
            col.Spacing(12);
            col.Item().Element(DatosCliente);
            col.Item().Element(TablaDetalle);
            col.Item().AlignRight().Element(Totales);

            if (_factura.Observaciones is not null)
            {
                col.Item().Text(t =>
                {
                    t.Span("Observaciones: ").SemiBold();
                    t.Span(_factura.Observaciones);
                });
            }
        });
    }

    private void DatosCliente(IContainer container)
    {
        var cliente = _factura.Cliente;

        container.Background(Colors.Grey.Lighten4).Padding(8).Table(tabla =>
        {
            tabla.ColumnsDefinition(c =>
            {
                c.ConstantColumn(95);
                c.RelativeColumn();
                c.ConstantColumn(70);
                c.RelativeColumn();
            });

            void Fila(string etiqueta, string valor)
            {
                tabla.Cell().Text(etiqueta).SemiBold();
                tabla.Cell().Text(valor);
            }

            Fila("Cliente:", cliente.RazonSocial);
            Fila("RUC / C.I.:", cliente.Identificacion);
            Fila("Dirección:", cliente.Direccion);
            Fila("Teléfono:", cliente.Telefono);
            Fila("Email:", cliente.Email);
        });
    }

    private void TablaDetalle(IContainer container)
    {
        container.Table(tabla =>
        {
            tabla.ColumnsDefinition(c =>
            {
                c.ConstantColumn(60);   // código
                c.RelativeColumn();     // descripción
                c.ConstantColumn(45);   // cantidad
                c.ConstantColumn(70);   // precio unitario
                c.ConstantColumn(40);   // IVA
                c.ConstantColumn(75);   // subtotal
            });

            tabla.Header(h =>
            {
                foreach (var titulo in new[] { "Código", "Descripción", "Cant.", "P. unit.", "IVA", "Subtotal" })
                {
                    h.Cell().Background(ColorPrincipal).Padding(5)
                        .Text(titulo).FontColor(Colors.White).SemiBold();
                }
            });

            var porcentaje = $"{_factura.PorcentajeIva.ToString("0.##", Cultura)} %";
            var indice = 0;
            foreach (var linea in _factura.Lineas)
            {
                var fondo = indice++ % 2 == 0 ? Colors.White : Colors.Grey.Lighten4;

                IContainer Celda(IContainer c) =>
                    c.Background(fondo).BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(5);

                tabla.Cell().Element(Celda).Text(linea.Producto.Codigo);
                tabla.Cell().Element(Celda).Text(linea.Producto.Nombre);
                tabla.Cell().Element(Celda).AlignRight().Text(linea.Cantidad.ToString(Cultura));
                tabla.Cell().Element(Celda).AlignRight().Text(Dinero(linea.Producto.PrecioUnitario));
                tabla.Cell().Element(Celda).AlignCenter().Text(linea.Producto.AplicaIva ? porcentaje : "0 %");
                tabla.Cell().Element(Celda).AlignRight().Text(Dinero(linea.Subtotal));
            }
        });
    }

    private void Totales(IContainer container)
    {
        var porcentaje = _factura.PorcentajeIva.ToString("0.##", Cultura);

        container.Width(230).Table(tabla =>
        {
            tabla.ColumnsDefinition(c =>
            {
                c.RelativeColumn();
                c.ConstantColumn(80);
            });

            void Fila(string etiqueta, decimal valor, bool resaltar = false)
            {
                Color fondo = resaltar ? Color.FromHex(ColorPrincipal) : Colors.White;
                Color color = resaltar ? Colors.White : Colors.Black;

                var textoEtiqueta = tabla.Cell().Background(fondo).Padding(3).Text(etiqueta).FontColor(color);
                var textoValor = tabla.Cell().Background(fondo).Padding(3).AlignRight().Text(Dinero(valor)).FontColor(color);
                if (resaltar)
                {
                    textoEtiqueta.Bold();
                    textoValor.Bold();
                }
            }

            Fila($"Subtotal {porcentaje} %", _factura.SubtotalConIva);
            Fila("Subtotal 0 %", _factura.SubtotalSinIva);
            Fila($"IVA {porcentaje} %", _factura.Iva);
            Fila("TOTAL", _factura.Total, resaltar: true);
        });
    }

    private static string Dinero(decimal valor) => "$ " + valor.ToString("N2", Cultura);
}
