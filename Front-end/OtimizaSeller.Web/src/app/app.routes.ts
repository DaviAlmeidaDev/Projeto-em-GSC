import { Routes } from '@angular/router';

import { Estoque } from './pages/estoque/estoque/estoque'
import { EstoqueNovo } from './pages/estoque/estoque-novo/estoque-novo';
import { EstoqueDetalhes } from './pages/estoque/estoque-detalhes/estoque-detalhes';

import { ClienteNovo } from './pages/usuario/cliente-novo/cliente-novo';
import { Perfil } from './pages/usuario/perfil/perfil';
import { Login } from './pages/usuario/login/login';
import { authGuard } from './pages/usuario/login/auth-guard/auth-guard';

import { ImportarVendas } from './pages/importar-vendas/importar-vendas';

import { Vendas } from './pages/vendas/vendas';

import { Previsao } from './pages/previsao/previsao';


export const routes: Routes = [
    { path: '', redirectTo: 'estoque', pathMatch: 'full' },

    { path: 'usuario/cliente/novo', component: ClienteNovo },
    { path: 'usuario/perfil', component: Perfil },
    { path: 'login', component: Login },

    { path: 'previsao', component: Previsao },

    { path: 'estoque', component: Estoque, canActivate: [authGuard] },
    { path: 'estoque/novo', component: EstoqueNovo, canActivate: [authGuard] },
    { path: 'estoque/detalhes/:idProduto', component: EstoqueDetalhes, canActivate: [authGuard] },

    { path: 'importar-vendas', component: ImportarVendas, canActivate: [authGuard] },

    { path: 'vendas', component: Vendas, canActivate: [authGuard] }

    // { path: 'importar-vendas-registrar', component: ImportarVendas }
];
