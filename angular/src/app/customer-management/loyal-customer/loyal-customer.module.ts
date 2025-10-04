import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';

import { LoyalCustomerRoutingModule } from './loyal-customer-routing.module';

import { LoyalCustomerComponent } from './loyal-customer.component';

@NgModule({
  declarations: [
    LoyalCustomerComponent
  ],
  imports: [
    CommonModule,
    LoyalCustomerRoutingModule
  ]
})
export class LoyalCustomerModule { }
