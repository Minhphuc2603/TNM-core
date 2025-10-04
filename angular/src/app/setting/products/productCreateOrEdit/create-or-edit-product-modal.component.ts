import { Component, Injector, OnInit } from '@angular/core';
import { AppComponentBase } from '@shared/common/app-component-base';
import { ProductServiceProxy, CreateUpdateProductDto, GetProductForEditOutputDto, CategoriesServiceProxy, CategoryDto, CategoryGroupsServiceProxy, GetCategoryGroupForViewDto } from '@shared/service-proxies/service-proxies';
import { finalize } from 'rxjs/operators';
import { BsModalRef } from 'ngx-bootstrap/modal';
import { Subject } from 'rxjs';

@Component({
    selector: 'app-create-or-edit-product-modal',
    templateUrl: './create-or-edit-product-modal.component.html',
    styleUrls: ['./create-or-edit-product-modal.component.less']
})
export class CreateOrEditProductModalComponent extends AppComponentBase implements OnInit {

    productId: number;
    product: CreateUpdateProductDto = new CreateUpdateProductDto();
    categories: CategoryDto[] = [];
    saving = false;
    onSave: Subject<any> = new Subject<any>();

    constructor(
        injector: Injector,
        private _productService: ProductServiceProxy,
        private _categoryService: CategoriesServiceProxy,
        private _categoryGroupsService: CategoryGroupsServiceProxy,
        public bsModalRef: BsModalRef
    ) {
        super(injector);
    }

    ngOnInit(): void {
        
        
        if (this.productId) {
            this.loadProduct();
        } else {
            this.product.status = 1; // Active by default
            this.product.stock = 0;
            this.product.price = 0;
            this.product.allowDelete = true;
            this.product.allowEdit = true;
        }
        
        // Load categories after a short delay to ensure modal is fully initialized
        setTimeout(() => {
            this.loadCategories();
        }, 100);
    }

    loadProduct(): void {
        this._productService.getProductForEdit(this.productId)
            .subscribe((result: GetProductForEditOutputDto) => {
                this.product = result.product;
            });
    }

        loadCategories(): void {
            console.log('Loading categories...');
            // First, get a valid CategoryGroupId to satisfy backend filter
            this._categoryGroupsService.getAll(
                '', // filter
                '', // nameFilter
                'id asc', // sorting
                0, // skipCount
                1 // maxResultCount
            ).subscribe((groups) => {
                const firstGroupId = groups?.items && groups.items.length > 0 ? groups.items[0].categoryGroup?.id : undefined;
                console.log('Resolved CategoryGroupId for categories query:', firstGroupId);

                this._categoryService.getAll(
                    '', // filter
                    '', // nameFilter
                    '', // codeFilter
                    '', // descriptionFilter
                    undefined, // maxStatusFilter
                    undefined, // minStatusFilter
                    undefined, // maxTypeFilter
                    undefined, // minTypeFilter
                    undefined, // maxOrderFilter
                    undefined, // minOrderFilter
                    '', // categoryGroupNameFilter
                    firstGroupId, // categoryGroupId - REQUIRED by backend
                    '', // sorting
                    0, // skipCount
                    1000 // maxResultCount
                ).subscribe((result) => {
                    console.log('API response:', result);
                    this.categories = result.items || [];
                    console.log('Loaded categories from API:', this.categories);
                }, (error) => {
                    console.error('Error loading categories from API:', error);
                    this.categories = [];
                    this.notify.error('Không thể tải danh mục: ' + error.message);
                });
            }, (error) => {
                console.error('Error loading category groups:', error);
                this.notify.error('Không thể tải nhóm danh mục: ' + error.message);
            });
        }

        ensureCategories(): void {
            console.log('ensureCategories triggered. Current categories length:', this.categories?.length);
            if (!this.categories || this.categories.length === 0) {
                console.log('Categories empty on interaction, loading now...');
                this.loadCategories();
            } else {
                console.log('Categories already loaded, skipping load');
            }
        }

    save(): void {
        console.log('Save button clicked');
        console.log('Product data:', this.product);
        
        // Basic validation
        if (!this.product.name || !this.product.name.trim()) {
            this.notify.error('Vui lòng nhập tên sản phẩm');
            return;
        }
        
        if (!this.product.code || !this.product.code.trim()) {
            this.notify.error('Vui lòng nhập mã sản phẩm');
            return;
        }
        
        if (!this.product.categoryId) {
            this.notify.error('Vui lòng chọn danh mục');
            return;
        }
        
            this.saving = true;
            console.log('Validation passed, saving...');

            console.log('Calling API with product:', this.product);
            
            this._productService.createOrUpdateProduct(this.product)
                .pipe(finalize(() => { this.saving = false; }))
                .subscribe(() => {
                    this.notify.success('Lưu sản phẩm thành công!');
                    this.onSave.next();
                    this.close();
                }, (error) => {
                    console.error('Save error:', error);
                    this.notify.error('Lưu sản phẩm thất bại: ' + error.message);
                });
    }

    onCategoryChange(event: any): void {
        console.log('Category changed:', event.target.value);
        console.log('Product categoryId:', this.product.categoryId);
    }

    testSave(): void {
        console.log('Test button clicked');
        console.log('Product object:', this.product);
        console.log('Product name:', this.product.name);
        console.log('Product code:', this.product.code);
        console.log('Product categoryId:', this.product.categoryId);
        console.log('Categories array:', this.categories);
        
        // Fill sample data for testing
        this.product.name = 'Test Product';
        this.product.code = 'TEST001';
        this.product.categoryId = 1;
        this.product.price = 100000;
        this.product.stock = 10;
        this.product.description = 'Test description';
        
        console.log('Filled sample data:', this.product);
    }

    close(): void {
        console.log('Close method called');
        this.bsModalRef.hide();
        console.log('Modal hidden');
    }
}
