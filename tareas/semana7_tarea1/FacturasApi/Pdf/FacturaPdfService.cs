using FacturasApi.Models;
using QuestPDF.Fluent;

namespace FacturasApi.Pdf;

public interface IFacturaPdfService
{
    byte[] Generar(Factura factura);
}

// Convierte una factura ya calculada en los bytes del archivo PDF.
public class FacturaPdfService : IFacturaPdfService
{
    public byte[] Generar(Factura factura) => new FacturaDocumento(factura).GeneratePdf();
}
