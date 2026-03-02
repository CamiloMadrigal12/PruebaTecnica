import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService, InventarioItem } from '../../services/api.service';

@Component({
  selector: 'app-inventario',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './inventario.html',
  styleUrl: './inventario.css',
})
export class Inventario implements OnInit {

  cargando = true;
  items: InventarioItem[] = [];
  error = '';
  filtro = '';

  constructor(private api: ApiService) {}

  ngOnInit(): void {
    this.cargar();
  }

  cargar() {
    this.cargando = true;
    this.error = '';

    this.api.obtenerInventario().subscribe({
      next: (data) => {
        this.items = data;
        this.cargando = false;
      },
      error: () => {
        this.error = 'No se pudo cargar el inventario.';
        this.cargando = false;
      }
    });
  }

  itemsFiltrados(): InventarioItem[] {
    const texto = (this.filtro || '').toLowerCase();

    return this.items.filter(p =>
      p.nombre.toLowerCase().includes(texto)
    );
  }

  reponer(producto: InventarioItem) {
    const entrada = prompt(`Cantidad a reponer para ${producto.nombre}:`);

    if (!entrada) return;

    const cantidad = Number(entrada);

    if (isNaN(cantidad) || cantidad <= 0) {
      alert('Cantidad inválida');
      return;
    }

    this.api.crearOrden({
      productoId: producto.id,
      cantidad: cantidad
    }).subscribe({
      next: () => {
        alert('Reposición realizada correctamente');
        this.cargar(); 
      },
      error: () => {
        alert('Error al realizar la reposición');
      }
    });
  }

}