import { NgModule } from '@angular/core';
import { AppSharedModule } from '@app/shared/app-shared.module';
import { AdminSharedModule } from '@app/admin/shared/admin-shared.module';
import { CategoryGroupRoutingModule } from './categoryGroup-routing.module';
import { CategoryGroupsComponent } from './categoryGroups.component';
import { ViewCategoryGroupModalComponent } from './categoryGroups/categoryGroupView/view-categoryGroup-modal.component';
import { CategoriesComponent } from './categories/categoryList/categories.component';
import { CreateOrEditCategoryModalComponent } from './categories/categoryCreateOrEdit/create-or-edit-category-modal.component';
import { ViewCategoryModalComponent } from './categories/categoryView/view-category-modal.component';

@NgModule({
    declarations: [
        CategoryGroupsComponent, 
        ViewCategoryGroupModalComponent,
        CategoriesComponent, 
        CreateOrEditCategoryModalComponent, 
        ViewCategoryModalComponent],
    imports: [AppSharedModule, CategoryGroupRoutingModule, AdminSharedModule],
})
export class CategoryGroupModule {}
