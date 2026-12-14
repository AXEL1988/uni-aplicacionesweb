// Tipos que devuelve la API (datos mock en el backend).
export interface Cliente {
  id: number;
  identificacion: string;
  razonSocial: string;
  direccion: string;
  telefono: string;
  email: string;
}

export interface Producto {
  id: number;
  codigo: string;
  nombre: string;
  precioUnitario: number;
  aplicaIva: boolean;
}

export interface ConfiguracionFactura {
  porcentajeIva: number;
}

// Lo que se envía para generar el PDF: solo IDs y cantidades (los precios los pone el servidor).
export interface GenerarFacturaRequest {
  clienteId: number;
  items: { productoId: number; cantidad: number }[];
  observaciones?: string;
}

// Línea de la factura en pantalla.
export interface LineaFactura {
  producto: Producto;
  cantidad: number;
}

// Archivo PDF recibido del backend.
export interface ArchivoPdf {
  nombre: string;
  contenido: Blob;
}
