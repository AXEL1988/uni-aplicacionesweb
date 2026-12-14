import { CurrencyPipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, computed, inject, OnDestroy, OnInit, signal } from '@angular/core';
import { DomSanitizer, SafeResourceUrl } from '@angular/platform-browser';
import { forkJoin } from 'rxjs';
import { mensajeDeError } from '../../core/errores';
import { FacturasService } from '../../core/facturas.service';
import { ArchivoPdf, Cliente, LineaFactura, Producto } from '../../core/modelos';
import { calcularTotales } from '../../core/totales';

@Component({
  selector: 'app-factura-nueva',
  imports: [CurrencyPipe],
  templateUrl: './factura-nueva.html',
})
export class FacturaNueva implements OnInit, OnDestroy {
  private readonly servicio = inject(FacturasService);
  private readonly sanitizer = inject(DomSanitizer);

  // Catálogos (mock del backend)
  readonly clientes = signal<Cliente[]>([]);
  readonly productos = signal<Producto[]>([]);
  readonly porcentajeIva = signal(0);
  readonly cargando = signal(true);

  // Factura en construcción
  readonly clienteId = signal<number | null>(null);
  readonly lineas = signal<LineaFactura[]>([]);
  readonly observaciones = signal('');
  readonly productoSeleccionado = signal<number | null>(null);
  readonly cantidad = signal(1);

  // Estado de la generación del PDF
  readonly generando = signal(false);
  readonly error = signal<string | null>(null);
  readonly pdf = signal<{ nombre: string; url: string; vista: SafeResourceUrl } | null>(null);

  readonly cliente = computed(() => this.clientes().find((c) => c.id === this.clienteId()) ?? null);
  readonly totales = computed(() => calcularTotales(this.lineas(), this.porcentajeIva()));
  readonly puedeGenerar = computed(
    () => this.clienteId() !== null && this.lineas().length > 0 && !this.generando(),
  );

  ngOnInit(): void {
    forkJoin({
      clientes: this.servicio.listarClientes(),
      productos: this.servicio.listarProductos(),
      configuracion: this.servicio.configuracion(),
    }).subscribe({
      next: ({ clientes, productos, configuracion }) => {
        this.clientes.set(clientes);
        this.productos.set(productos);
        this.porcentajeIva.set(configuracion.porcentajeIva);
        this.cargando.set(false);
      },
      error: async (e: HttpErrorResponse) => {
        this.error.set(await mensajeDeError(e));
        this.cargando.set(false);
      },
    });
  }

  ngOnDestroy(): void {
    this.liberarPdf();
  }

  seleccionarCliente(valor: string): void {
    this.clienteId.set(valor ? Number(valor) : null);
  }

  agregarLinea(): void {
    const producto = this.productos().find((p) => p.id === this.productoSeleccionado());
    const cantidad = Math.trunc(this.cantidad());
    if (!producto || cantidad < 1) return;

    // Si el producto ya está en la factura se suma la cantidad.
    this.lineas.update((lineas) =>
      lineas.some((l) => l.producto.id === producto.id)
        ? lineas.map((l) => (l.producto.id === producto.id ? { ...l, cantidad: l.cantidad + cantidad } : l))
        : [...lineas, { producto, cantidad }],
    );
    this.productoSeleccionado.set(null);
    this.cantidad.set(1);
  }

  cambiarCantidad(productoId: number, valor: string): void {
    const cantidad = Math.max(1, Math.trunc(Number(valor) || 1));
    this.lineas.update((lineas) => lineas.map((l) => (l.producto.id === productoId ? { ...l, cantidad } : l)));
  }

  quitarLinea(productoId: number): void {
    this.lineas.update((lineas) => lineas.filter((l) => l.producto.id !== productoId));
  }

  // Llena la factura con datos de ejemplo para la demo.
  cargarEjemplo(): void {
    const productos = this.productos();
    const ejemplo: [number, number][] = [[1, 2], [2, 2], [4, 3], [5, 1], [6, 1]];
    this.clienteId.set(this.clientes()[1]?.id ?? null);
    this.lineas.set(
      ejemplo
        .map(([id, cantidad]) => ({ producto: productos.find((p) => p.id === id)!, cantidad }))
        .filter((l) => l.producto),
    );
    this.observaciones.set('Pago a 30 días');
  }

  limpiar(): void {
    this.clienteId.set(null);
    this.lineas.set([]);
    this.observaciones.set('');
    this.error.set(null);
    this.liberarPdf();
  }

  // Botón principal: pide el PDF a la API, lo descarga y muestra la vista previa.
  generarPdf(): void {
    if (!this.puedeGenerar()) return;
    this.generando.set(true);
    this.error.set(null);

    this.servicio
      .generarPdf({
        clienteId: this.clienteId()!,
        items: this.lineas().map((l) => ({ productoId: l.producto.id, cantidad: l.cantidad })),
        observaciones: this.observaciones().trim() || undefined,
      })
      .subscribe({
        next: (archivo) => {
          this.mostrarPdf(archivo);
          this.descargar();
          this.generando.set(false);
        },
        error: async (e: HttpErrorResponse) => {
          this.error.set(await mensajeDeError(e));
          this.generando.set(false);
        },
      });
  }

  descargar(): void {
    const pdf = this.pdf();
    if (!pdf) return;
    const enlace = document.createElement('a');
    enlace.href = pdf.url;
    enlace.download = pdf.nombre;
    enlace.click();
  }

  private mostrarPdf(archivo: ArchivoPdf): void {
    this.liberarPdf();
    const url = URL.createObjectURL(archivo.contenido);
    // La URL blob: es generada por la propia app, por eso se puede marcar como segura para el iframe.
    this.pdf.set({ nombre: archivo.nombre, url, vista: this.sanitizer.bypassSecurityTrustResourceUrl(url) });
  }

  private liberarPdf(): void {
    const actual = this.pdf();
    if (actual) URL.revokeObjectURL(actual.url);
    this.pdf.set(null);
  }
}
