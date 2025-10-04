import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { QuoteComponent } from './quote.component';

const routes: Routes = [
  {
    path: '',
    component: QuoteComponent,
    pathMatch: 'full',
  },
  {
    path: 'dashboard',
    component: QuoteComponent,
    pathMatch: 'full',
  },
  {
    path: 'list',
    component: QuoteComponent,
    pathMatch: 'full',
  },
  {
    path: 'approve',
    component: QuoteComponent,
    pathMatch: 'full',
  },
  {
    path: 'report',
    component: QuoteComponent,
    pathMatch: 'full',
  },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class QuoteRoutingModule { }
