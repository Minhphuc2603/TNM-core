import { NgModule, CUSTOM_ELEMENTS_SCHEMA } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ModalModule } from 'ngx-bootstrap/modal';
import { BsDropdownModule } from 'ngx-bootstrap/dropdown';
import { ServiceProxyModule } from '@shared/service-proxies/service-proxy.module';
import { PrimengTableHelper } from '@shared/helpers/PrimengTableHelper';
import { ButtonModule } from 'primeng/button';
import { PaginatorModule } from 'primeng/paginator';


import { ProductsRoutingModule } from './products-routing.module';
import { ProductsComponent } from './products.component';
import { ProductListComponent } from './productList/productList.component';
import { CreateOrEditProductModalComponent } from './productCreateOrEdit/create-or-edit-product-modal.component';
import { ViewProductModalComponent } from './productView/view-product-modal.component';

@NgModule({
    imports: [
        CommonModule,
        FormsModule,
        ModalModule.forRoot(),
        BsDropdownModule.forRoot(),
        ServiceProxyModule,
        ButtonModule,
        PaginatorModule,
        ProductsRoutingModule
    ],
    declarations: [
        ProductsComponent,
        ProductListComponent,
        CreateOrEditProductModalComponent,
        ViewProductModalComponent
    ],
    providers: [
        PrimengTableHelper
    ],
    schemas: [CUSTOM_ELEMENTS_SCHEMA]
})
export class ProductsModule { }
