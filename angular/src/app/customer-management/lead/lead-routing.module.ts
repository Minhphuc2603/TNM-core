import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { LeadComponent } from './lead.component';

const routes: Routes = [
  {
    path: '',
    component: LeadComponent,
    pathMatch: 'full',
  },
  {
    path: 'dashboard',
    component: LeadComponent,
    pathMatch: 'full',
  },
  {
    path: 'list',
    component: LeadComponent,
    pathMatch: 'full',
  },
  {
    path: 'report',
    component: LeadComponent,
    pathMatch: 'full',
  },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class LeadRoutingModule { }
