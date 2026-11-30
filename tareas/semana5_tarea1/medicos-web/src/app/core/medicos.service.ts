import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Especialidad, Medico, NuevoMedico } from './modelos';

// Acceso a la API de médicos y especialidades.
@Injectable({ providedIn: 'root' })
export class MedicosService {
  private readonly http = inject(HttpClient);

  // Seleccionar: llena la tabla
  listar(): Observable<Medico[]> {
    return this.http.get<Medico[]>('/api/medicos');
  }

  // Seleccionar: llena el combo de especialidades
  listarEspecialidades(): Observable<Especialidad[]> {
    return this.http.get<Especialidad[]>('/api/especialidades');
  }

  // Insertar
  crear(medico: NuevoMedico): Observable<Medico> {
    return this.http.post<Medico>('/api/medicos', medico);
  }
}
