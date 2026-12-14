import { LineaFactura } from './modelos';

export interface Totales {
  subtotalConIva: number;
  subtotalSinIva: number;
  iva: number;
  total: number;
}

const redondear = (valor: number) => Math.round((valor + Number.EPSILON) * 100) / 100;

// Vista previa de los totales en pantalla. Usa la misma regla que el backend
// (IVA sobre la base gravada), pero el valor oficial es el que sale en el PDF.
export function calcularTotales(lineas: LineaFactura[], porcentajeIva: number): Totales {
  let subtotalConIva = 0;
  let subtotalSinIva = 0;
  for (const linea of lineas) {
    const subtotal = redondear(linea.producto.precioUnitario * linea.cantidad);
    if (linea.producto.aplicaIva) subtotalConIva += subtotal;
    else subtotalSinIva += subtotal;
  }
  subtotalConIva = redondear(subtotalConIva);
  subtotalSinIva = redondear(subtotalSinIva);
  const iva = redondear((subtotalConIva * porcentajeIva) / 100);
  return { subtotalConIva, subtotalSinIva, iva, total: redondear(subtotalConIva + subtotalSinIva + iva) };
}
