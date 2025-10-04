import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { RolesComponent } from './roles.component';
import { RoleInformationComponent } from './role-information.component';
import { RoleParentComponent } from './role-parent.component';

const routes: Routes = [
    {
        path: '',
        component: RoleParentComponent,
        children: [
            {
                path: '',
                component: RolesComponent
            },
            {
                path: 'role-information',
                component: RoleInformationComponent
            },
        ]
    },
];

@NgModule({
    imports: [RouterModule.forChild(routes)],
    exports: [RouterModule],
})
export class RolesRoutingModule {}
