import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { CustomerComponent } from './customer.component';

const routes: Routes = [
  {
    path: '',
    component: CustomerComponent,
    pathMatch: 'full',
  },
  {
    path: 'dashboard',
    component: CustomerComponent,
    pathMatch: 'full',
  },
  {
    path: 'list',
    component: CustomerComponent,
    pathMatch: 'full',
  },
  {
    path: 'report',
    component: CustomerComponent,
    pathMatch: 'full',
  },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class CustomerRoutingModule { }
