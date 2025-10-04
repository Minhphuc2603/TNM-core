import { Component, Injector, ViewChild } from '@angular/core';
import { CategoriesServiceProxy, CategoryDto, CategoryGroupDto, CategoryGroupsServiceProxy, SubsystemsConsts } from '@shared/service-proxies/service-proxies';
import { AppComponentBase } from '@shared/common/app-component-base';
import { CreateOrEditCategoryModalComponent } from '../categoryCreateOrEdit/create-or-edit-category-modal.component';
import { ViewCategoryModalComponent } from '../categoryView/view-category-modal.component';
import { Table } from 'primeng/table';
import { Paginator } from 'primeng/paginator';
import { LazyLoadEvent } from 'primeng/api';
import { filter as _filter } from 'lodash-es';
import { finalize } from 'rxjs/operators';

@Component({
    templateUrl: './categories.component.html',
    // encapsulation: ViewEncapsulation.None,
    // animations: [appModuleAnimation()],
    selector: 'app-categories',
    styleUrls: ['./categories.component.less'],
})
export class CategoriesComponent extends AppComponentBase {
    @ViewChild('createOrEditCategoryModal', { static: true }) createOrEditCategoryModal: CreateOrEditCategoryModalComponent;
    @ViewChild('viewCategoryModal', { static: true }) viewCategoryModal: ViewCategoryModalComponent;

    @ViewChild('dataTable', { static: true }) dataTable: Table;
    @ViewChild('paginator', { static: true }) paginator: Paginator;

    advancedFiltersAreShown = false;
    filterText = '';
    nameFilter = '';
    codeFilter = '';
    descriptionFilter = '';
    maxStatusFilter: number;
    maxStatusFilterEmpty: number;
    minStatusFilter: number;
    minStatusFilterEmpty: number;
    maxTypeFilter: number;
    maxTypeFilterEmpty: number;
    minTypeFilter: number;
    minTypeFilterEmpty: number;
    maxOrderFilter: number;
    maxOrderFilterEmpty: number;
    minOrderFilter: number;
    minOrderFilterEmpty: number;
    categoryGroupNameFilter = '';
    lista: Array<any> = []

    selectedCategory: CategoryGroupDto
    listCategoryGroup: Array<CategoryGroupDto>;
    listSubsystem: Array<SubsystemsConsts> = [];
    selectSubsystem: SubsystemsConsts
    cols: Array<any> = []
    listDanhMucSelected: CategoryDto[];
    isCheckAll = false

    constructor(
        injector: Injector,
        private _categoriesServiceProxy: CategoriesServiceProxy,
        private _categoryGroupsServiceProxy: CategoryGroupsServiceProxy,
    ) {
        super(injector);
    }

    ngOnInit() {
        this.cols = [
            { field: "name", header: this.l('DataName'), colWith: '30%', textAlign: 'left' },
            { field: "code", header: this.l('DataCode'), colWith: '20%', textAlign: 'center' },
            { field: "order", header: this.l('Order'), colWith: '20%', textAlign: 'center' },
            { field: "type", header: this.l('DefaultSelection'), colWith: '15%', textAlign: 'center' },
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
        //lựa chọn tất cả phân hệ
        this.listSubsystem.push(new SubsystemsConsts({ id: 100, name: "Tất cả phân hệ", nameTranslate: this.l('AllSubsystems') }))
        this.selectSubsystem = this.listSubsystem.find(x => x.id == 100)
        this.changeSubsystem()
    }

    getCategories(event?: LazyLoadEvent) {
        // if (this.primengTableHelper.shouldResetPaging(event)) {
        //     this.paginator.changePage(0);
        //     if (this.primengTableHelper.records && this.primengTableHelper.records.length > 0) {
        //         return;
        //     }
        // }
        
        this.primengTableHelper.showLoadingIndicator();

        this._categoriesServiceProxy
            .getAll(
                this.filterText,
                this.nameFilter,
                this.codeFilter,
                this.descriptionFilter,
                this.maxStatusFilter == null ? this.maxStatusFilterEmpty : this.maxStatusFilter,
                this.minStatusFilter == null ? this.minStatusFilterEmpty : this.minStatusFilter,
                this.maxTypeFilter == null ? this.maxTypeFilterEmpty : this.maxTypeFilter,
                this.minTypeFilter == null ? this.minTypeFilterEmpty : this.minTypeFilter,
                this.maxOrderFilter == null ? this.maxOrderFilterEmpty : this.maxOrderFilter,
                this.minOrderFilter == null ? this.minOrderFilterEmpty : this.minOrderFilter,
                this.categoryGroupNameFilter,
                this.selectedCategory?.id,
                this.primengTableHelper.getSorting(this.dataTable),
                this.primengTableHelper.getSkipCount(this.paginator, event),
                this.primengTableHelper.getMaxResultCount(this.paginator, event),
            )
            .subscribe((result) => {
                this.primengTableHelper.totalRecordsCount = result.totalCount;
                this.primengTableHelper.records = result.items;
                this.listDanhMucSelected = result.items.filter(x => x.status == 1)
                this.primengTableHelper.hideLoadingIndicator();
            });
    }

    reloadPage(): void {
        this.paginator.changePage(this.paginator.getPage());
    }

    createCategory(): void {
        this.createOrEditCategoryModal.show();
    }

    deleteCategory(category: CategoryDto): void {
        this.message.confirm('', this.l('AreYouSure'), (isConfirmed) => {
            if (isConfirmed) {
                this._categoriesServiceProxy.delete(category.id).subscribe(() => {
                    this.reloadPage();
                    this.notify.success(this.l('SuccessfullyDeleted'));
                });
            }
        });
    }

    changeCategoryType(category: CategoryDto) {
        category.type = category.type == 1 ? 2 : 1
        this._categoriesServiceProxy
            .updateType(category)
            .pipe(
                finalize(() => {

                })
            )
            .subscribe(() => {
                this.notify.info(this.l('SavedSuccessfully'));
                this.getCategories()
            });
    }

    changeCategoryStatus(category?: CategoryDto) {
        let listCategoryId = []
        let statusValue = 1
        if (category) {
            listCategoryId = [category.id]
            statusValue = category.status == 1 ? 2 : 1
        }
        else {
            listCategoryId = this.primengTableHelper.records.map(x => x.id)
            statusValue = this.listDanhMucSelected.length == this.primengTableHelper.records.length ? 1 : 2
        }
        this._categoriesServiceProxy
            .updateStatus(statusValue, listCategoryId)
            .pipe(
                finalize(() => {
                })
            )
            .subscribe(() => {
                this.notify.info(this.l('SavedSuccessfully'));
            });
    }

    async changeSubsystem() {
        let result = await this._categoriesServiceProxy.getAllCategoryGroup(this.selectSubsystem.id).toPromise()
        this.listCategoryGroup = result
        this.selectedCategory = new CategoryGroupDto()
        this.primengTableHelper.records = []
        //chọn nhóm dữ liệu đầu tiên
        if (this.listCategoryGroup.length) {
            this.selectedCategory = this.listCategoryGroup[0]
            this.getCategories()
            this.primengTableHelper.records = []
        }
    }
}
