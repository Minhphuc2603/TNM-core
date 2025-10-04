import { PermissionCheckerService } from 'abp-ng2-module';
import { AppSessionService } from '@shared/common/session/app-session.service';
import { Injectable } from '@angular/core';
import { AppMenu } from './app-menu';
import { AppMenuItem } from './app-menu-item';

@Injectable()
export class AppNavigationService {
    constructor(
        private _permissionCheckerService: PermissionCheckerService,
        private _appSessionService: AppSessionService
    ) { }

    getMenu(): AppMenu {
        return new AppMenu('MainMenu', 'MainMenu', [
            new AppMenuItem('Dashboard', 'Pages.Administration.Host.Dashboard', 'assets/common/images/menu/dashboard.png', '/app/admin/hostDashboard'),
            new AppMenuItem('Dashboard', 'Pages.Tenant.Dashboard', 'assets/common/images/menu/dashboard.png', '/app/main/dashboard'),
            new AppMenuItem('Tenants', 'Pages.Tenants', 'assets/common/images/menu/tenant.png', '/app/admin/tenants'),
            new AppMenuItem('Editions', 'Pages.Editions', 'assets/common/images/menu/version.png', '/app/admin/editions'),
            new AppMenuItem('Administration', '', 'assets/common/images/menu/admin.png', '', [],
                [
                    new AppMenuItem('AuditLogs', 'Pages.Administration.AuditLogs', 'assets/common/images/menu/notebook.png', '/app/admin/auditLogs'),
                ]
            ),
            new AppMenuItem('Hồ sơ yêu cầu', 'Pages.CustomerManagement', 'assets/common/images/menu/information.png', '/app/customer-management', [],
                [
                    new AppMenuItem('Lead', 'Pages.CustomerManagement.Lead', 'assets/common/images/menu/documents.png', '/app/customer-management/lead'),
                    new AppMenuItem('Opportunity', 'Pages.CustomerManagement.Opportunity', 'assets/common/images/menu/create.png', '/app/customer-management/opportunity'),
                    new AppMenuItem('Bids', 'Pages.CustomerManagement.Bids', 'assets/common/images/menu/forward-right.png', '/app/customer-management/bid'),
                    new AppMenuItem('Quote', 'Pages.CustomerManagement.Quote', 'assets/common/images/menu/unread-lines.png', '/app/customer-management/quote'),
                    new AppMenuItem('Customers', 'Pages.CustomerManagement.Customers', 'assets/common/images/menu/unread-lines.png', '/app/customer-management/customer'),
                    new AppMenuItem('CustomerCare', 'Pages.CustomerManagement.CustomerCare', 'assets/common/images/menu/unread-lines.png', '/app/customer-management/customer-care'),
                ]
            ),
            new AppMenuItem('Quản trị hệ thống', '', 'assets/common/images/menu/setting.png', '/app/setting', [],
                [
                    new AppMenuItem('RoleManager', 'Pages.Settings.Roles', 'assets/common/images/menu/minimalistic.png', '/app/setting/roles'),
                    new AppMenuItem('SystemParameter', 'Pages.Settings.SystemParameters', 'assets/common/images/menu/tuning-square.png', '/app/setting/system-parameter'),
                    new AppMenuItem('CategoryGroups', 'Pages.Settings.CategoryGroups', 'assets/common/images/menu/fine-tuning.png', '/app/setting/categoryGroups'),
                    new AppMenuItem('Products', 'Pages.Settings.CategoryGroups', 'assets/common/images/menu/box.png', '/app/setting/products'),
                    new AppMenuItem('OrganizationUnits', 'Pages.Settings.OrganizationUnits', 'assets/common/images/menu/diagram-subtask.png', '/app/setting/organization-units'),
                    new AppMenuItem('Users', 'Pages.Settings.Users', 'assets/common/images/menu/user.png', '/app/admin/users'),
                    new AppMenuItem('Sao lưu & phục hồi', 'Pages.Settings.Users', 'assets/common/images/menu/refresh-square.png', '/app/admin/users'),
                    new AppMenuItem('Nhật ký hệ thống', 'Pages.Settings.Users', 'assets/common/images/menu/documents-minimalistic.png', '/app/admin/users'),
                    new AppMenuItem('Thông tin tích hợp', 'Pages.Settings.Users', 'assets/common/images/menu/usb-square.png', '/app/admin/users'),
                ]
            ),
        ]);
    }

    checkChildMenuItemPermission(menuItem: AppMenuItem): boolean {
        for (let i = 0; i < menuItem.items.length; i++) {
            let subMenuItem = menuItem.items[i];

            if (subMenuItem.permissionName === '' || subMenuItem.permissionName === null) {
                if (subMenuItem.route) {
                    return true;
                }
            } else if (this._permissionCheckerService.isGranted(subMenuItem.permissionName)) {
                return true;
            }

            if (subMenuItem.items && subMenuItem.items.length) {
                let isAnyChildItemActive = this.checkChildMenuItemPermission(subMenuItem);
                if (isAnyChildItemActive) {
                    return true;
                }
            }
        }
        return false;
    }

    showMenuItem(menuItem: AppMenuItem): boolean {
        if (
            menuItem.permissionName === 'Pages.Administration.Tenant.SubscriptionManagement' &&
            this._appSessionService.tenant &&
            !this._appSessionService.tenant.edition
        ) {
            return false;
        }

        let hideMenuItem = false;

        if (menuItem.requiresAuthentication && !this._appSessionService.user) {
            hideMenuItem = true;
        }

        if (menuItem.permissionName && !this._permissionCheckerService.isGranted(menuItem.permissionName)) {
            hideMenuItem = true;
        }

        if (this._appSessionService.tenant || !abp.multiTenancy.ignoreFeatureCheckForHostUsers) {
            if (menuItem.hasFeatureDependency() && !menuItem.featureDependencySatisfied()) {
                hideMenuItem = true;
            }
        }

        if (!hideMenuItem && menuItem.items && menuItem.items.length) {
            return this.checkChildMenuItemPermission(menuItem);
        }

        return !hideMenuItem;
    }

    /**
     * Returns all menu items recursively
     */
    getAllMenuItems(): AppMenuItem[] {
        let menu = this.getMenu();
        let allMenuItems: AppMenuItem[] = [];
        menu.items.forEach((menuItem) => {
            allMenuItems = allMenuItems.concat(this.getAllMenuItemsRecursive(menuItem));
        });

        return allMenuItems;
    }

    private getAllMenuItemsRecursive(menuItem: AppMenuItem): AppMenuItem[] {
        if (!menuItem.items) {
            return [menuItem];
        }

        let menuItems = [menuItem];
        menuItem.items.forEach((subMenu) => {
            menuItems = menuItems.concat(this.getAllMenuItemsRecursive(subMenu));
        });

        return menuItems;
    }
}
