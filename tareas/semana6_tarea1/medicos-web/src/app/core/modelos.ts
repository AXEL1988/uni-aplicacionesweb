// Tipos que devuelve y recibe la API (mismos nombres que los DTO de .NET).

export interface Usuario {
  usuario: string;
  nombre: string;
  rol: 'Admin' | 'Consulta';
}

export interface Credenciales {
  usuario: string;
  password: string;
}

export interface Especialidad {
  id: number;
  nombre: string;
  descripcion: string;
}

export interface Medico {
  id: number;
  nombres: string;
  apellidos: string;
  cedula: string;
  telefono: string;
  email: string;
  especialidadId: number;
  especialidad: string;
}

export type NuevoMedico = Omit<Medico, 'id' | 'especialidad'>;
