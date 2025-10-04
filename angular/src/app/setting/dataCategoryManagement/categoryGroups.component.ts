import { Component, Injector, ViewEncapsulation, ViewChild } from '@angular/core';
import { CategoryGroupsServiceProxy, CategoryGroup_SubsystemsServiceProxy, CategoryGroupDto, GetCategoryGroupForViewDto, CreateOrEditCategoryGroupSubsystemDto, CreateOrEditCategoryGroupSubsystemModelInput, SubsystemsConsts } from '@shared/service-proxies/service-proxies';
import { AppComponentBase } from '@shared/common/app-component-base';

import { ViewCategoryGroupModalComponent } from './categoryGroups/categoryGroupView/view-categoryGroup-modal.component';
import { appModuleAnimation } from '@shared/animations/routerTransition';
import { Table } from 'primeng/table';
import { Paginator } from 'primeng/paginator';
import { LazyLoadEvent } from 'primeng/api';
import { filter as _filter } from 'lodash-es';
import { CategoriesComponent } from './categories/categoryList/categories.component';

@Component({
    templateUrl: './categoryGroups.component.html',
    encapsulation: ViewEncapsulation.None,
    styleUrls: ['./categoryGroups.component.less'],
    animations: [appModuleAnimation()],
})
export class CategoryGroupsComponent extends AppComponentBase {
    @ViewChild('viewCategoryGroupModal', { static: true }) viewCategoryGroupModal: ViewCategoryGroupModalComponent;
    @ViewChild('appCategories', { static: true }) appCategories: CategoriesComponent;

    @ViewChild('dataTable', { static: true }) dataTable: Table;
    @ViewChild('paginator', { static: true }) paginator: Paginator;

    advancedFiltersAreShown = false;
    filterText = '';
    nameFilter = '';
    categoryCountFilter = '';

    @ViewChild('myTable') myTable: Table;
    selectSubsystem: any

    listSubsystem: Array<SubsystemsConsts> = []
    selectedSubsystem: SubsystemsConsts
    globalFilter: string = ''
    activeIndex1 = 0
    cols: Array<any> = []
    listCategorySelected: Array<any> = []
    listCategoryGroup: Array<GetCategoryGroupForViewDto> = []
    saving = false;
    categorySubsystem: CreateOrEditCategoryGroupSubsystemModelInput = new CreateOrEditCategoryGroupSubsystemModelInput();
    checkAll: boolean = false;
    isLazyLoad = false;

    constructor(
        injector: Injector,
        private _categoryGroupsServiceProxy: CategoryGroupsServiceProxy,
        private _categoryGroup_SubsystemServiceProxy: CategoryGroup_SubsystemsServiceProxy,
    ) {
        super(injector);
    }

    ngOnInit() {
        this.cols = [
            { field: "stt", header: "#", colWith: '5%', textAlign: 'center' },
            { field: "select", header: this.l('Operation'), colWith: '10%', textAlign: 'center' },
            { field: "name", header: this.l('GroupedData'), colWith: '40%', textAlign: 'left' },
            { field: "subsystemCount", header: this.l('NumberOfSubsystemUsages'), colWith: '30%', textAlign: 'center' },
            { field: "thaoTac", header: this.l('Actions'), colWith: '15%', textAlign: 'center' },
        ]
        this.getAllSubsystem()
    }

    async getAllSubsystem() {
        let result = await this._categoryGroupsServiceProxy.getAllSubsystem().toPromise()
        this.listSubsystem = result.listSubsystem.map(x => {
            x.nameTranslate = this.l(x.name)
            return Object.assign(x)
        })
        //lựa chọn phân hệ đầu tiên
        if (this.listSubsystem.length) {
            this.selectedSubsystem = this.listSubsystem[0];
            this.getDataFirst();
        }
    }

    async getDataFirst() {
        this.paginator.changePage(0);
        let result = await this._categoryGroupsServiceProxy.getAll(
            this.filterText,
            this.nameFilter,
            this.primengTableHelper.getSorting(this.dataTable),
            this.primengTableHelper.getSkipCount(this.paginator, null),
            this.primengTableHelper.getMaxResultCount(this.paginator, null)
        ).toPromise()

        this.primengTableHelper.totalRecordsCount = result.totalCount;
        this.listCategoryGroup = result.items
        this.primengTableHelper.records = result.items;
        this.primengTableHelper.hideLoadingIndicator();
        this.listCategorySelected = result.items.filter(x => x.categoryGroup.subsystemId.includes(this.selectedSubsystem.id))
        this.changeSubsystem();
        this.isLazyLoad = true;
    }

    getCategoryGroups(event?: LazyLoadEvent) {
        if (this.isLazyLoad) {
            // if (this.primengTableHelper.shouldResetPaging(event)) {
            //     this.paginator.changePage(0);
            //     if (this.primengTableHelper.records && this.primengTableHelper.records.length > 0) {
            //         return;
            //     }
            // }
            this.primengTableHelper.showLoadingIndicator();

            this._categoryGroupsServiceProxy
                .getAll(
                    this.filterText,
                    this.nameFilter,
                    this.primengTableHelper.getSorting(this.dataTable),
                    this.primengTableHelper.getSkipCount(this.paginator, event),
                    this.primengTableHelper.getMaxResultCount(this.paginator, event)
                )
                .subscribe((result) => {
                    this.primengTableHelper.totalRecordsCount = result.totalCount;
                    this.listCategoryGroup = result.items

                    this.primengTableHelper.records = result.items;
                    this.primengTableHelper.hideLoadingIndicator();
                    this.listCategorySelected = result.items.filter(x => x.categoryGroup.subsystemId.includes(this.selectedSubsystem.id))
                });
        }
    }

    reloadPage(): void {
        this.paginator.changePage(this.paginator.getPage());
    }

    deleteCategoryGroup(categoryGroup: CategoryGroupDto): void {
        this.message.confirm('', this.l('AreYouSure'), (isConfirmed) => {
            if (isConfirmed) {
                this._categoryGroupsServiceProxy.delete(categoryGroup.id).subscribe(() => {
                    this.reloadPage();
                    this.notify.success(this.l('SuccessfullyDeleted'));
                });
            }
        });
    }

    changeSubsystem() {
        this.paginator.changePage(0);
    }

    async save(data: GetCategoryGroupForViewDto) {
        this.saving = true;
        this.categorySubsystem.createOrEditCategoryGroupSubsystemModelDto =
            new CreateOrEditCategoryGroupSubsystemDto({ subsystemId: this.selectedSubsystem.id, categoryGroupId: data.categoryGroup.id })
        this.categorySubsystem.subsystemId = this.selectedSubsystem.id

        await this._categoryGroup_SubsystemServiceProxy.createOrEdit(this.categorySubsystem).toPromise()
        this.saving = false;
        this.notify.info(this.l('SavedSuccessfully'));
        this.getCategoryGroups()
    }

    changeTabview(tabIndex: number) {
        if (tabIndex == 0) {
            this.activeIndex1 = 0
            this.appCategories.changeSubsystem()
        }
        else {
            this.activeIndex1 = 1
        }
    }

}
