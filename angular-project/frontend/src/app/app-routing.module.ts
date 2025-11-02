import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { HomeComponent } from './pages/home/home.component';

const routes: Routes = [
  { 
    path: '', 
    component: HomeComponent,
    pathMatch: 'full'
  },
  { 
    path: 'sobre', 
    loadChildren: () => import('./pages/sobre/sobre.module').then(m => m.SobreModule)
  },
  { 
    path: 'contato', 
    loadChildren: () => import('./pages/contato/contato.module').then(m => m.ContatoModule)
  },
  { path: 'sobre', loadChildren: () => import('./pages/sobre/sobre.module').then(m => m.SobreModule) },
  { path: 'contato', loadChildren: () => import('./pages/contato/contato.module').then(m => m.ContatoModule) },
  { 
    path: '**', 
    redirectTo: '' 
  }
];

@NgModule({
  imports: [RouterModule.forRoot(routes, {
    scrollPositionRestoration: 'enabled',
    anchorScrolling: 'enabled',
    scrollOffset: [0, 80] // Ajuste para o header fixo
  })],
  exports: [RouterModule]
})
export class AppRoutingModule { }
