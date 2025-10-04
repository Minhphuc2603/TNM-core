import { NgModule } from '@angular/core';
import { AppSharedModule } from '@app/shared/app-shared.module';
import { AdminSharedModule } from '@app/admin/shared/admin-shared.module';
import { CompanyInformationRoutingModule } from './companyInformation-routing.module';
import { CompanyInformationsComponent } from './companyInformations.component';
import { CreateOrEditCompanyInformationComponent } from './create-or-edit-companyInformation.component';
import { ViewCompanyInformationComponent } from './view-companyInformation.component';

@NgModule({
    declarations: [
        CompanyInformationsComponent,
        CreateOrEditCompanyInformationComponent,
        ViewCompanyInformationComponent,
    ],
    imports: [AppSharedModule, CompanyInformationRoutingModule, AdminSharedModule],
})
export class CompanyInformationModule {}
