import { Component, Injector, ViewEncapsulation, ViewChild } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { CompanyInformationsServiceProxy, CompanyInformationDto } from '@shared/service-proxies/service-proxies';
import { NotifyService } from 'abp-ng2-module';
import { AppComponentBase } from '@shared/common/app-component-base';
import { TokenAuthServiceProxy } from '@shared/service-proxies/service-proxies';

import { appModuleAnimation } from '@shared/animations/routerTransition';
import { Table } from 'primeng/table';
import { Paginator } from 'primeng/paginator';
import { LazyLoadEvent } from 'primeng/api';
import { FileDownloadService } from '@shared/utils/file-download.service';
import { filter as _filter } from 'lodash-es';
import { DateTimeService } from '@app/shared/common/timing/date-time.service';

@Component({
    templateUrl: './companyInformations.component.html',
    encapsulation: ViewEncapsulation.None,
    animations: [appModuleAnimation()],
})
export class CompanyInformationsComponent extends AppComponentBase {
    @ViewChild('dataTable', { static: true }) dataTable: Table;
    @ViewChild('paginator', { static: true }) paginator: Paginator;

    advancedFiltersAreShown = false;
    filterText = '';
    nameFilter = '';
    logoUrlFilter = '';
    registeredAddressFilter = '';
    addressFilter = '';
    phoneFilter = '';
    emailFilter = '';
    taxCodeFilter = '';
    legalRepresentativeFilter = '';
    positionNameFilter = '';
    websiteFilter = '';

    constructor(
        injector: Injector,
        private _companyInformationsServiceProxy: CompanyInformationsServiceProxy,
        private _notifyService: NotifyService,
        private _tokenAuth: TokenAuthServiceProxy,
        private _activatedRoute: ActivatedRoute,
        private _fileDownloadService: FileDownloadService,
        private _router: Router,
        private _dateTimeService: DateTimeService
    ) {
        super(injector);
    }

    getCompanyInformations(event?: LazyLoadEvent) {
        if (this.primengTableHelper.shouldResetPaging(event)) {
            this.paginator.changePage(0);
            if (this.primengTableHelper.records && this.primengTableHelper.records.length > 0) {
                return;
            }
        }

        this.primengTableHelper.showLoadingIndicator();

        this._companyInformationsServiceProxy
            .getAll(
                this.filterText,
                this.nameFilter,
                this.logoUrlFilter,
                this.registeredAddressFilter,
                this.addressFilter,
                this.phoneFilter,
                this.emailFilter,
                this.taxCodeFilter,
                this.legalRepresentativeFilter,
                this.positionNameFilter,
                this.websiteFilter,
                this.primengTableHelper.getSorting(this.dataTable),
                this.primengTableHelper.getSkipCount(this.paginator, event),
                this.primengTableHelper.getMaxResultCount(this.paginator, event)
            )
            .subscribe((result) => {
                this.primengTableHelper.totalRecordsCount = result.totalCount;
                this.primengTableHelper.records = result.items;
                this.primengTableHelper.hideLoadingIndicator();
            });
    }

    reloadPage(): void {
        this.paginator.changePage(this.paginator.getPage());
    }

    createCompanyInformation(): void {
        this._router.navigate(['/app/main/companyInformations/companyInformations/createOrEdit']);
    }

    deleteCompanyInformation(companyInformation: CompanyInformationDto): void {
        this.message.confirm('', this.l('AreYouSure'), (isConfirmed) => {
            if (isConfirmed) {
                this._companyInformationsServiceProxy.delete(companyInformation.id).subscribe(() => {
                    this.reloadPage();
                    this.notify.success(this.l('SuccessfullyDeleted'));
                });
            }
        });
    }

    exportToExcel(): void {
        this._companyInformationsServiceProxy
            .getCompanyInformationsToExcel(
                this.filterText,
                this.nameFilter,
                this.logoUrlFilter,
                this.registeredAddressFilter,
                this.addressFilter,
                this.phoneFilter,
                this.emailFilter,
                this.taxCodeFilter,
                this.legalRepresentativeFilter,
                this.positionNameFilter,
                this.websiteFilter
            )
            .subscribe((result) => {
                this._fileDownloadService.downloadTempFile(result);
            });
    }

    resetFilters(): void {
        this.filterText = '';
        this.nameFilter = '';
        this.logoUrlFilter = '';
        this.registeredAddressFilter = '';
        this.addressFilter = '';
        this.phoneFilter = '';
        this.emailFilter = '';
        this.taxCodeFilter = '';
        this.legalRepresentativeFilter = '';
        this.positionNameFilter = '';
        this.websiteFilter = '';

        this.getCompanyInformations();
    }
}
