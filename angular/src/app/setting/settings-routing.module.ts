import { NgModule } from '@angular/core';
import { RouterModule } from '@angular/router';

@NgModule({
    imports: [
        RouterModule.forChild([
            {
                path: '',
                children: [
                    {
                        path: 'roles',
                        loadChildren: () => import('./roles/roles.module').then(m => m.RolesModule),
                        data: { permission: 'Pages.Settings.CategoryGroups' }
                    },
                    {
                        path: 'categoryGroups',
                        loadChildren: () => import('./dataCategoryManagement/categoryGroup.module').then(m => m.CategoryGroupModule),
                        data: { permission: 'Pages.Settings.CategoryGroups' }
                    },
                    {
                        path: 'system-parameter',
                        loadChildren: () => import('./system-parameter/system-parameter.module').then((m) => m.SystemParameterModule),
                        data: { permission: 'Pages.Settings.SystemParameters' },
                    },
                    {
                        path: 'organization-units',
                        loadChildren: () => import('./organization-units/organization-units.module').then((m) => m.OrganizationUnitsModule),
                        data: { permission: 'Pages.Settings.OrganizationUnits' },
                    },
                    {
                        path: 'products',
                        loadChildren: () => import('./products/products.module').then((m) => m.ProductsModule),
                        data: { permission: 'Pages.Settings.CategoryGroups' }
                    },
                ],
            },
        ]),
    ],
    exports: [RouterModule],
})
export class SettingsRoutingModule {}
