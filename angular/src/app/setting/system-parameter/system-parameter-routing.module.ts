import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { SystemParameterComponent } from './system-parameter.component';

const routes: Routes = [
  {
    path: '',
    component: SystemParameterComponent,
    pathMatch: 'full',
  },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class SystemParameterRoutingModule { }
