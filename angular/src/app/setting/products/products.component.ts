import { Component, Injector, OnInit } from '@angular/core';

@Component({
    selector: 'app-products',
    templateUrl: './products.component.html',
    styleUrls: ['./products.component.less']
})
export class ProductsComponent implements OnInit {

    constructor(
        injector: Injector
    ) {
    }

    ngOnInit(): void {
        console.log('ProductsComponent initialized');
    }
}
