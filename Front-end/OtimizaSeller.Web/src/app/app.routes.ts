import { Routes } from '@angular/router';

import { Estoque } from './pages/estoque/estoque/estoque'
import { EstoqueNovo } from './pages/estoque/estoque-novo/estoque-novo';
import { EstoqueDetalhes } from './pages/estoque/estoque-detalhes/estoque-detalhes';
import { ImportarVendas } from './pages/importar-vendas/importar-vendas';

export const routes: Routes = [
    { path: '', redirectTo: 'importar-vendas', pathMatch: 'full' },

    { path: 'estoque', component: Estoque, },
    { path: 'estoque/novo', component: EstoqueNovo, },
    { path: 'estoque/detalhes/:idProduto', component: EstoqueDetalhes, },
    
    { path: 'importar-vendas', component: ImportarVendas }
    
    // { path: 'importar-vendas-registrar', component: ImportarVendas }
];
