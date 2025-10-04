import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { CategoryGroupsComponent } from './categoryGroups.component';

const routes: Routes = [
    {
        path: '',
        component: CategoryGroupsComponent,
        pathMatch: 'full',
    },
];

@NgModule({
    imports: [RouterModule.forChild(routes)],
    exports: [RouterModule],
})
export class CategoryGroupRoutingModule {}
