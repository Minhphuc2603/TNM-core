import { PermissionCheckerService } from 'abp-ng2-module';
import {
    Injector,
    Component,
    OnInit,
    ViewEncapsulation,
    AfterViewInit,
    Input,
} from '@angular/core';
import { AppComponentBase } from '@shared/common/app-component-base';
import { AppMenu } from './app-menu';
import { AppNavigationService } from './app-navigation.service';
import { NavigationEnd, NavigationCancel, Router } from '@angular/router';
import { filter } from 'rxjs/operators';
import { FormattedStringValueExtracter } from '@shared/helpers/FormattedStringValueExtracter';
import * as objectPath from 'object-path';
import { AppMenuItem } from './app-menu-item';
import { MenuComponent, DrawerComponent, ToggleComponent, ScrollComponent } from '@metronic/app/kt/components';

@Component({
    templateUrl: './side-bar-menu.component.html',
    selector: 'side-bar-menu',
    encapsulation: ViewEncapsulation.None,
})
export class SideBarMenuComponent extends AppComponentBase implements OnInit, AfterViewInit {
    menu: AppMenu = null;

    currentRouteUrl = '';
    insideTm: any;
    outsideTm: any;

    @Input() iconMenu = false;
    @Input() listAllUrl = [];

    constructor(
        injector: Injector,
        public router: Router,
        public permission: PermissionCheckerService,
        private _appNavigationService: AppNavigationService
    ) {
        super(injector);
    }

    ngOnInit() {
        this.menu = this._appNavigationService.getMenu();

        this.currentRouteUrl = this.router.url.split(/[?#]/)[0];

        this.router.events
            .pipe(filter((event) => event instanceof NavigationEnd))
            .subscribe((event) => (this.currentRouteUrl = this.router.url.split(/[?#]/)[0]));

        this.router.events
            .pipe(filter((event) => event instanceof NavigationEnd || event instanceof NavigationCancel))
            .subscribe((event) => {
                this.reinitializeMenu();
            });
    }

    ngAfterViewInit(): void {
        this.scrollToCurrentMenuElement();
    }

    reinitializeMenu(): void {
        setTimeout(() => {
            MenuComponent.reinitialization();
            DrawerComponent.reinitialization();
            ToggleComponent.reinitialization();
            ScrollComponent.reinitialization();
        }, 50);
    }

    showMenuItem(menuItem: AppMenuItem): boolean {
        return this._appNavigationService.showMenuItem(menuItem);
    }

    selectMenu(route: string) {
        let findUrlLv2 = this.listAllUrl.find(x => x.url == route && x.level == 2);

        let findUrlLv3 = findUrlLv2 ? this.listAllUrl.find(x => x.parentId == findUrlLv2.id && x.level == 3) : null;
        
        //tìm kiếm xem menu hiện tại có menu cấp 3 hay không
        if(!findUrlLv3) {
            //nếu không có thì redirect đến route của menu đang xét
            this.router.navigate([route]);
        } else {
            //nếu có thì tìm kiếm và redirect đến route của menu cấp 3 đầu tiên
            let findListUrlLv3 = this.listAllUrl.filter(x => x.parentId == findUrlLv3.parentId && this.permission.isGranted(x.permissionName));

            findListUrlLv3.sort((p1, p2) => (p1.id > p2.id) ? 1 : (p1.id < p2.id) ? -1 : 0);
            
            this.router.navigate([findListUrlLv3[0].url]);
        }
    }

    checkActive(item: AppMenuItem) {
        let findUrlLv3 = this.listAllUrl.find(x => x.url == this.router.url && x.level == 3);
        
        if(!findUrlLv3) {
            return this.router.url === item.route 
        } else {
            let findUrlLv2 = this.listAllUrl.find(x => x.id == findUrlLv3.parentId);
            
            let findUrlLv1 = this.listAllUrl.find(x => x.id == findUrlLv2.parentId);
            if(findUrlLv2.url == item.route || findUrlLv1.url == item.route) {
                return true;
            }
            else return false;
        }

    }

    isMenuItemIsActive(item: AppMenuItem): boolean {
        if (item.items.length) {
            return this.isMenuRootItemIsActive(item);
        }

        if (!item.route) {
            return false;
        }

        let urlTree = this.router.parseUrl(this.currentRouteUrl.replace(/\/$/, ''));
        let urlString = '/' + urlTree.root.children.primary.segments.map((segment) => segment.path).join('/');
        let exactMatch = urlString === item.route.replace(/\/$/, '');
        if (!exactMatch && item.routeTemplates) {
            for (let i = 0; i < item.routeTemplates.length; i++) {
                let result = new FormattedStringValueExtracter().Extract(urlString, item.routeTemplates[i]);
                if (result.IsMatch) {
                    return true;
                }
            }
        }
        return exactMatch;
    }

    isMenuRootItemIsActive(item: { items: any; }): boolean {
        let result = false;

        for (const subItem of item.items) {
            result = this.isMenuItemIsActive(subItem);
            if (result) {
                return true;
            }
        }

        return false;
    }

    scrollToCurrentMenuElement(): void {
        const path = location.pathname;
        const menuItem = document.querySelector("a[href='" + path + "']");
        if (menuItem) {
            menuItem.scrollIntoView({ block: 'center' });
        }
    }

    getItemCssClasses(item: AppMenuItem, parentItem: AppMenuItem) {
        let classes = 'menu-item';

        if (item.items.length) {
            if (!this.iconMenu) {
                classes += ' menu-accordion';
            } else {
                if (parentItem == null) {
                    classes += ' menu-dropdown';
                } else {
                    classes += ' menu-accordion';
                }
            }
        }

        // custom class for menu item
        const customClass = objectPath.get(item, 'custom-class');
        if (customClass) {
            classes += ' ' + customClass;
        }

        if (this.iconMenu && parentItem == null) {
            classes += ' pb-3';
        }

        if (!this.iconMenu && parentItem == null && this.isMenuItemIsActive(item)) {
            classes += ' show';
        }

        if(this.checkActive(item)) {
            classes += ' show';
        }

        return classes;
    }

    getSubMenuItemCssClass(item: AppMenuItem, parentItem: AppMenuItem): string {
        let classes = 'menu-sub';

        if (!this.iconMenu) {
            classes += ' menu-sub-accordion';
        } else {
            if (parentItem == null) {
                classes += ' menu-sub-dropdown px-1 py-4';
            } else {
                classes += ' menu-sub-accordion';
            }
        }

        return classes;
    }
}
