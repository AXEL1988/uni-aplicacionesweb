import { describe, expect, it } from 'vitest';
import { LineaFactura, Producto } from './modelos';
import { calcularTotales } from './totales';

const producto = (id: number, precioUnitario: number, aplicaIva: boolean): Producto => ({
  id,
  codigo: `P-${id}`,
  nombre: `Producto ${id}`,
  precioUnitario,
  aplicaIva,
});

describe('calcularTotales', () => {
  it('calcula subtotales, IVA y total igual que el backend', () => {
    const lineas: LineaFactura[] = [
      { producto: producto(1, 749.9, true), cantidad: 2 },
      { producto: producto(4, 12.75, true), cantidad: 3 },
      { producto: producto(6, 28, false), cantidad: 1 },
    ];

    expect(calcularTotales(lineas, 15)).toEqual({
      subtotalConIva: 1538.05,
      subtotalSinIva: 28,
      iva: 230.71,
      total: 1796.76,
    });
  });

  it('sin líneas todo es cero', () => {
    expect(calcularTotales([], 15)).toEqual({ subtotalConIva: 0, subtotalSinIva: 0, iva: 0, total: 0 });
  });
});
