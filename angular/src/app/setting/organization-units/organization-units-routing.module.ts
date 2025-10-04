import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { OrganizationUnitsComponent } from './organization-units.component';

const routes: Routes = [
    {
        path: '',
        component: OrganizationUnitsComponent,
        pathMatch: 'full',
    },
];

@NgModule({
    imports: [RouterModule.forChild(routes)],
    exports: [RouterModule],
})
export class OrganizationUnitsRoutingModule {}
