import { Component, ViewChild, Injector, Output, EventEmitter, OnInit, ElementRef } from '@angular/core';
import { finalize } from 'rxjs/operators';
import {
    CompanyInformationsServiceProxy,
    CreateOrEditCompanyInformationDto,
} from '@shared/service-proxies/service-proxies';
import { AppComponentBase } from '@shared/common/app-component-base';
import { ActivatedRoute, Router } from '@angular/router';
import { appModuleAnimation } from '@shared/animations/routerTransition';
import { BreadcrumbItem } from '@app/shared/common/sub-header/sub-header.component';

import { DateTimeService } from '@app/shared/common/timing/date-time.service';

@Component({
    templateUrl: './create-or-edit-companyInformation.component.html',
    animations: [appModuleAnimation()],
})
export class CreateOrEditCompanyInformationComponent extends AppComponentBase implements OnInit {
    active = false;
    saving = false;

    companyInformation: CreateOrEditCompanyInformationDto = new CreateOrEditCompanyInformationDto();

    breadcrumbs: BreadcrumbItem[] = [
        new BreadcrumbItem(this.l('CompanyInformation'), '/app/main/companyInformations/companyInformations'),
        new BreadcrumbItem(this.l('Entity_Name_Plural_Here') + '' + this.l('Details')),
    ];

    constructor(
        injector: Injector,
        private _activatedRoute: ActivatedRoute,
        private _companyInformationsServiceProxy: CompanyInformationsServiceProxy,
        private _router: Router,
        private _dateTimeService: DateTimeService
    ) {
        super(injector);
    }

    ngOnInit(): void {
        this.show(this._activatedRoute.snapshot.queryParams['id']);
    }

    show(companyInformationId?: number): void {
        if (!companyInformationId) {
            this.companyInformation = new CreateOrEditCompanyInformationDto();
            this.companyInformation.id = companyInformationId;

            this.active = true;
        } else {
            this._companyInformationsServiceProxy
                .getCompanyInformationForEdit(companyInformationId)
                .subscribe((result) => {
                    this.companyInformation = result.companyInformation;

                    this.active = true;
                });
        }
    }

    save(): void {
        this.saving = true;

        this._companyInformationsServiceProxy
            .createOrEdit(this.companyInformation)
            .pipe(
                finalize(() => {
                    this.saving = false;
                })
            )
            .subscribe((x) => {
                this.saving = false;
                this.notify.info(this.l('SavedSuccessfully'));
                this._router.navigate(['/app/main/companyInformations/companyInformations']);
            });
    }

    saveAndNew(): void {
        this.saving = true;

        this._companyInformationsServiceProxy
            .createOrEdit(this.companyInformation)
            .pipe(
                finalize(() => {
                    this.saving = false;
                })
            )
            .subscribe((x) => {
                this.saving = false;
                this.notify.info(this.l('SavedSuccessfully'));
                this.companyInformation = new CreateOrEditCompanyInformationDto();
            });
    }
}
