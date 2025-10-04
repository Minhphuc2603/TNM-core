import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { LoyalCustomerComponent } from './loyal-customer.component';

const routes: Routes = [
  {
    path: '',
    component: LoyalCustomerComponent,
    pathMatch: 'full',
  },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class LoyalCustomerRoutingModule { }
