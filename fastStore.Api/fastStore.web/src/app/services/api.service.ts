import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface InventarioItem {
  id: number;
  nombre: string;
  precio: number;
  stockActual: number;
  stockMinimo: number;
  categoria: string;
}

export interface CrearOrdenRequest {
  productoId: number;
  cantidad: number;
}

@Injectable({ providedIn: 'root' })
export class ApiService {
  private baseUrl = 'http://localhost:5091/api';

  constructor(private http: HttpClient) {}

  obtenerInventario(): Observable<InventarioItem[]> {
    return this.http.get<InventarioItem[]>(`${this.baseUrl}/Inventario`);
  }

  obtenerStockBajo(): Observable<InventarioItem[]> {
    return this.http.get<InventarioItem[]>(`${this.baseUrl}/Inventario/low-stock`);
  }

  crearOrden(data: CrearOrdenRequest): Observable<any> {
    return this.http.post(`${this.baseUrl}/Orders`, data);
  }
}