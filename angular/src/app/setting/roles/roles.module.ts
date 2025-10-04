import { NgModule } from '@angular/core';
import { RolesRoutingModule } from './roles-routing.module';
import { AdminSharedModule } from '@app/admin/shared/admin-shared.module';
import { AppSharedModule } from '@app/shared/app-shared.module';
import { RolesComponent } from './roles.component';
import { CreateOrEditRoleModalComponent } from './create-or-edit-role-modal.component';
import { RoleInformationComponent } from './role-information.component';
import { RoleParentComponent } from './role-parent.component';

@NgModule({
    declarations: [RolesComponent, CreateOrEditRoleModalComponent, RoleInformationComponent, RoleParentComponent],
    imports: [AppSharedModule, AdminSharedModule, RolesRoutingModule],
})
export class RolesModule {}
