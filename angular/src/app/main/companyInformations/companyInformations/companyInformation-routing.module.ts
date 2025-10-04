import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { CompanyInformationsComponent } from './companyInformations.component';
import { CreateOrEditCompanyInformationComponent } from './create-or-edit-companyInformation.component';
import { ViewCompanyInformationComponent } from './view-companyInformation.component';

const routes: Routes = [
    {
        path: '',
        component: CompanyInformationsComponent,
        pathMatch: 'full',
    },

    {
        path: 'createOrEdit',
        component: CreateOrEditCompanyInformationComponent,
        pathMatch: 'full',
    },

    {
        path: 'view',
        component: ViewCompanyInformationComponent,
        pathMatch: 'full',
    },
];

@NgModule({
    imports: [RouterModule.forChild(routes)],
    exports: [RouterModule],
})
export class CompanyInformationRoutingModule {}
