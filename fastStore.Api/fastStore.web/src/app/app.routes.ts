import { Routes } from '@angular/router';
import { Inventario } from './pages/inventario/inventario';
import { StockBajo } from './pages/stock-bajo/stock-bajo';
import { CrearOrden } from './pages/crear-orden/crear-orden';

export const routes: Routes = [
  { path: '', redirectTo: 'inventario', pathMatch: 'full' },
  { path: 'inventario', component: Inventario },
  { path: 'stock-bajo', component: StockBajo },
  { path: 'crear-orden', component: CrearOrden }
];