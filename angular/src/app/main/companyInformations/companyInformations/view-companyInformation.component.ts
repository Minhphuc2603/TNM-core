import { AppConsts } from '@shared/AppConsts';
import { Component, ViewChild, Injector, Output, EventEmitter, OnInit } from '@angular/core';
import { ModalDirective } from 'ngx-bootstrap/modal';
import {
    CompanyInformationsServiceProxy,
    GetCompanyInformationForViewDto,
    CompanyInformationDto,
} from '@shared/service-proxies/service-proxies';
import { AppComponentBase } from '@shared/common/app-component-base';
import { ActivatedRoute } from '@angular/router';
import { appModuleAnimation } from '@shared/animations/routerTransition';
import { BreadcrumbItem } from '@app/shared/common/sub-header/sub-header.component';
@Component({
    templateUrl: './view-companyInformation.component.html',
    animations: [appModuleAnimation()],
})
export class ViewCompanyInformationComponent extends AppComponentBase implements OnInit {
    active = false;
    saving = false;

    item: GetCompanyInformationForViewDto;

    breadcrumbs: BreadcrumbItem[] = [
        new BreadcrumbItem(this.l('CompanyInformation'), '/app/main/companyInformations/companyInformations'),
        new BreadcrumbItem(this.l('CompanyInformations') + '' + this.l('Details')),
    ];
    constructor(
        injector: Injector,
        private _activatedRoute: ActivatedRoute,
        private _companyInformationsServiceProxy: CompanyInformationsServiceProxy
    ) {
        super(injector);
        this.item = new GetCompanyInformationForViewDto();
        this.item.companyInformation = new CompanyInformationDto();
    }

    ngOnInit(): void {
        this.show(this._activatedRoute.snapshot.queryParams['id']);
    }

    show(companyInformationId: number): void {
        this._companyInformationsServiceProxy.getCompanyInformationForView(companyInformationId).subscribe((result) => {
            this.item = result;
            this.active = true;
        });
    }
}
