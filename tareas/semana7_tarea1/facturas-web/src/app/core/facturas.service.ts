import { HttpClient, HttpResponse } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { map, Observable } from 'rxjs';
import { ArchivoPdf, Cliente, ConfiguracionFactura, GenerarFacturaRequest, Producto } from './modelos';

@Injectable({ providedIn: 'root' })
export class FacturasService {
  private readonly http = inject(HttpClient);

  listarClientes(): Observable<Cliente[]> {
    return this.http.get<Cliente[]>('/api/clientes');
  }

  listarProductos(): Observable<Producto[]> {
    return this.http.get<Producto[]>('/api/productos');
  }

  configuracion(): Observable<ConfiguracionFactura> {
    return this.http.get<ConfiguracionFactura>('/api/facturas/configuracion');
  }

  // POST /api/facturas/pdf: la respuesta es binaria (Blob), por eso responseType: 'blob'.
  // Se lee la cabecera Content-Disposition para conocer el nombre del archivo.
  generarPdf(datos: GenerarFacturaRequest): Observable<ArchivoPdf> {
    return this.http
      .post('/api/facturas/pdf', datos, { responseType: 'blob', observe: 'response' })
      .pipe(map((respuesta) => ({ nombre: nombreArchivo(respuesta), contenido: respuesta.body! })));
  }
}

function nombreArchivo(respuesta: HttpResponse<Blob>): string {
  const cabecera = respuesta.headers.get('Content-Disposition') ?? '';
  const coincidencia = /filename\*?=(?:UTF-8'')?"?([^";]+)"?/i.exec(cabecera);
  return coincidencia ? decodeURIComponent(coincidencia[1]) : 'factura.pdf';
}
