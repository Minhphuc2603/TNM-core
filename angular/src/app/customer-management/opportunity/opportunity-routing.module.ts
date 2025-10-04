import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { OpportunityComponent } from './opportunity.component';

const routes: Routes = [
  {
    path: '',
    component: OpportunityComponent,
    pathMatch: 'full',
  },
  {
    path: 'dashboard',
    component: OpportunityComponent,
    pathMatch: 'full',
  },
  {
    path: 'list',
    component: OpportunityComponent,
    pathMatch: 'full',
  },
  {
    path: 'approve',
    component: OpportunityComponent,
    pathMatch: 'full',
  },
  {
    path: 'report',
    component: OpportunityComponent,
    pathMatch: 'full',
  },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class OpportunityRoutingModule { }
