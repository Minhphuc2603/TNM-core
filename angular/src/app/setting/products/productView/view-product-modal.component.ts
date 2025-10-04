import { Component, Injector, OnInit } from '@angular/core';
import { AppComponentBase } from '@shared/common/app-component-base';
import { ProductServiceProxy, GetProductForEditOutputDto } from '@shared/service-proxies/service-proxies';
import { BsModalRef } from 'ngx-bootstrap/modal';

@Component({
    selector: 'app-view-product-modal',
    templateUrl: './view-product-modal.component.html',
    styleUrls: ['./view-product-modal.component.less']
})
export class ViewProductModalComponent extends AppComponentBase implements OnInit {

    productId: number;
    product: GetProductForEditOutputDto = new GetProductForEditOutputDto();

    constructor(
        injector: Injector,
        private _productService: ProductServiceProxy,
        public bsModalRef: BsModalRef
    ) {
        super(injector);
    }

    ngOnInit(): void {
        this.loadProduct();
    }

    loadProduct(): void {
        this._productService.getProductForEdit(this.productId)
            .subscribe((result: GetProductForEditOutputDto) => {
                this.product = result;
            });
    }

    close(): void {
        this.bsModalRef.hide();
    }
}
