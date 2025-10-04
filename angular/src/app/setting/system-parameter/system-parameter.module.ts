import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AppSharedModule } from '@app/shared/app-shared.module';
import { AdminSharedModule } from '@app/admin/shared/admin-shared.module';

import { SystemParameterRoutingModule } from './system-parameter-routing.module';

import { SystemParameterComponent } from './system-parameter.component';


@NgModule({
  declarations: [
    SystemParameterComponent
  ],
  imports: [
    CommonModule,
    SystemParameterRoutingModule,
    AppSharedModule,
    AdminSharedModule
  ]
})
export class SystemParameterModule { }
