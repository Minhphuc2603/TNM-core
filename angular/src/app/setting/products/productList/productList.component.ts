import { Component, Injector, OnInit, ViewChild } from '@angular/core';
import { AppComponentBase } from '@shared/common/app-component-base';
import { ProductServiceProxy, ProductDto, PagedResultDtoOfProductDto } from '@shared/service-proxies/service-proxies';
import { CreateOrEditProductModalComponent } from '../productCreateOrEdit/create-or-edit-product-modal.component';
import { ViewProductModalComponent } from '../productView/view-product-modal.component';
import { Table } from 'primeng/table';
import { LazyLoadEvent } from 'primeng/api';
import { Paginator } from 'primeng/paginator';
import { finalize } from 'rxjs/operators';
import { PrimengTableHelper } from '@shared/helpers/PrimengTableHelper';
import { BsModalService, BsModalRef } from 'ngx-bootstrap/modal';

@Component({
    selector: 'app-product-list',
    templateUrl: './productList.component.html',
    styleUrls: ['./productList.component.less']
})
export class ProductListComponent extends AppComponentBase implements OnInit {

    @ViewChild('dataTable', { static: true }) dataTable: Table;
    @ViewChild('paginator', { static: true }) paginator: Paginator;

    filterText = '';
    nameFilter = '';
    codeFilter = '';
    descriptionFilter = '';
    maxPriceFilter: number | undefined;
    minPriceFilter: number | undefined;
    maxStockFilter: number | undefined;
    minStockFilter: number | undefined;
    maxStatusFilter: number | undefined;
    minStatusFilter: number | undefined;
    categoryNameFilter = '';
    categoryId: number | undefined;
    unitFilter = '';

    products: any[] = [];
    totalRecords: number;
    modalRef: BsModalRef;
    rows: number = 10;
    first: number = 0;

    constructor(
        injector: Injector,
        private _productService: ProductServiceProxy,
        public primengTableHelper: PrimengTableHelper,
        private _modalService: BsModalService
    ) {
        super(injector);
    }

    ngOnInit(): void {
        this.getProducts();
    }

    getProducts(event?: LazyLoadEvent | { first?: number; rows?: number }): void {
        console.log('getProducts called with event:', event);
        
        if (!event) {
            event = { first: 0, rows: 10 };
        }

      
        if (event && event.hasOwnProperty('first') && event.hasOwnProperty('rows')) {
           
            console.log('Call from clearFilters, skipping shouldResetPaging');
        } else if (this.primengTableHelper.shouldResetPaging(event)) {
            if (this.paginator) {
                this.paginator.changePage(0);
            }
        }

        this.primengTableHelper.showLoadingIndicator();

        const safeSorting = this.dataTable ? this.primengTableHelper.getSorting(this.dataTable) : 'id asc';
        const currentRows = (event as any)?.rows ?? this.rows ?? 10;
        const currentFirst = (event as any)?.first ?? this.first ?? 0;

       
        this.first = currentFirst;
        this.rows = currentRows;
        
        console.log('Current state:', {
            first: this.first,
            rows: this.rows,
            filterText: this.filterText,
            nameFilter: this.nameFilter
        });

        const input = {
            filter: this.filterText || undefined,
            nameFilter: this.nameFilter || undefined,
            codeFilter: this.codeFilter || undefined,
            descriptionFilter: this.descriptionFilter || undefined,
            maxPriceFilter: this.maxPriceFilter || undefined,
            minPriceFilter: this.minPriceFilter || undefined,
            maxStockFilter: this.maxStockFilter || undefined,
            minStockFilter: this.minStockFilter || undefined,
            maxStatusFilter: this.maxStatusFilter || undefined,
            minStatusFilter: this.minStatusFilter || undefined,
            categoryNameFilter: this.categoryNameFilter || undefined,
            categoryId: this.categoryId || undefined,
            unitFilter: this.unitFilter || undefined,
            sorting: safeSorting,
            maxResultCount: currentRows,
            skipCount: currentFirst
        } as any;

        console.log('API input:', input);

        this._productService.getAll(
            input.filter,
            input.nameFilter,
            input.codeFilter,
            input.descriptionFilter,
            input.maxPriceFilter,
            input.minPriceFilter,
            input.maxStockFilter,
            input.minStockFilter,
            input.maxStatusFilter,
            input.minStatusFilter,
            input.categoryNameFilter,
            input.categoryId,
            input.unitFilter,
            input.sorting,
            input.skipCount,
            input.maxResultCount
        )
            .pipe(finalize(() => {
                console.log('API call completed, hiding loading indicator');
                this.primengTableHelper.hideLoadingIndicator();
            }))
            .subscribe(result => {
                console.log('API response received:', result);
                this.products = result.items || [];
                this.totalRecords = result.totalCount || 0;
                console.log('Products updated:', this.products);
                console.log('Total records:', this.totalRecords);
            }, error => {
                console.error('API error:', error);
                this.products = [];
                this.totalRecords = 0;
                this.notify.error('Không thể tải danh sách sản phẩm: ' + error.message);
            });
    }

    onPageChange(e: any): void {
        console.log('Paginator page change:', e);
        this.rows = e.rows;
        this.first = e.first;
        this.getProducts({ first: e.first, rows: e.rows });
    }

    updateStatus(product: any, status: number): void {
        console.log('updateStatus called:', product, status);
    }

    clearFilters(): void {
        console.log('clearFilters called');
        
        this.filterText = '';
        this.nameFilter = '';
        this.codeFilter = '';
        this.descriptionFilter = '';
        this.maxPriceFilter = undefined;
        this.minPriceFilter = undefined;
        this.maxStockFilter = undefined;
        this.minStockFilter = undefined;
        this.maxStatusFilter = undefined;
        this.minStatusFilter = undefined;
        this.categoryNameFilter = '';
        this.categoryId = undefined;
        this.unitFilter = '';


        this.first = 0;
        this.rows = 10;
        
   
        if (this.paginator) {
            this.paginator.first = 0;
            this.paginator.rows = 10;
        }
        
        console.log('About to call getProducts');
       
        this.getProducts({ first: 0, rows: 10 });
    }

    createProduct(): void {
        this.showCreateOrEditProductModal();
    }

    viewProduct(product: any): void {
        this.showViewProductModal(product);
    }

    editProduct(product: any): void {
        this.showCreateOrEditProductModal(product.id);
    }

    deleteProduct(product: any): void {
        this.message.confirm(
            'Bạn có chắc chắn muốn xóa sản phẩm "' + product.name + '" không?',
            'Xác nhận xóa',
            (isConfirmed) => {
                if (isConfirmed) {
                    this._productService.deleteProduct(product.id).subscribe(() => {
                        this.getProducts();
                        this.notify.success('Xóa sản phẩm thành công!');
                    }, (error) => {
                        console.error('Delete error:', error);
                        this.notify.error('Xóa sản phẩm thất bại: ' + error.message);
                    });
                }
            }
        );
    }

    showCreateOrEditProductModal(id?: number): void {
        console.log('Opening create/edit modal with productId:', id);

        this.modalRef = this._modalService.show(
            CreateOrEditProductModalComponent,
            {
                class: 'modal-lg',
                initialState: {
                    productId: id,
                },
            }
        );



        this.modalRef.content.onSave.subscribe(() => {

            this.getProducts();
        });


        this.modalRef.onHidden?.subscribe(() => {
            console.log('Modal hidden event triggered');
        });
    }

    showViewProductModal(product: any): void {
        this.modalRef = this._modalService.show(
            ViewProductModalComponent,
            {
                class: 'modal-lg',
                initialState: {
                    productId: product.id,
                },
            }
        );
    }
}
