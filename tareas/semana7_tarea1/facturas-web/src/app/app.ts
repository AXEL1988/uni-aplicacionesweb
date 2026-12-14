import { Component } from '@angular/core';
import { FacturaNueva } from './paginas/factura-nueva/factura-nueva';

@Component({
  selector: 'app-root',
  imports: [FacturaNueva],
  template: `
    <nav class="navbar navbar-dark bg-primary">
      <div class="container">
        <span class="navbar-brand fw-semibold">Facturación</span>
        <span class="badge text-bg-light">Datos mock</span>
      </div>
    </nav>
    <main class="container py-4">
      <app-factura-nueva />
    </main>
  `,
})
export class App {}
