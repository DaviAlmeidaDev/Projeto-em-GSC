import { Routes } from '@angular/router';

import { Estoque } from './pages/estoque/estoque'
import { ImportarVendas } from './pages/importar-vendas/importar-vendas';

export const routes: Routes = [
    { path: '', redirectTo: 'importar-vendas', pathMatch: 'full' },

    { path: 'estoque', component: Estoque, },
    { path: 'importar-vendas', component: ImportarVendas }
    // { path: 'importar-vendas-registrar', component: ImportarVendas }
];
