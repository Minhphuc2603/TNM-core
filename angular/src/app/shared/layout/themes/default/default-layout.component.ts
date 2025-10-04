import { Injector, Component, OnInit } from '@angular/core';
import { ThemesLayoutBaseComponent } from '@app/shared/layout/themes/themes-layout-base.component';
import { UrlHelper } from '@shared/helpers/UrlHelper';
import { AppConsts } from '@shared/AppConsts';
import { DateTimeService } from '@app/shared/common/timing/date-time.service';
import { Router, NavigationEnd } from '@angular/router';
import { filter } from 'rxjs/operators';
import { PermissionCheckerService } from 'abp-ng2-module';

@Component({
    templateUrl: './default-layout.component.html',
    selector: 'default-layout',
})
export class DefaultLayoutComponent extends ThemesLayoutBaseComponent implements OnInit {

    remoteServiceBaseUrl: string = AppConsts.remoteServiceBaseUrl;
    currentRoute: string;
    currentUrl: any;
    listAllUrl: any;
    listUrlLevel3: any = [];
    index = 0;

    constructor(injector: Injector, _dateTimeService: DateTimeService, private router: Router, private _permissionCheckerService: PermissionCheckerService) {
        super(injector, _dateTimeService);
    }

    getListUrlLevel2() {
        if(this.index == 0) {
            let findUrlLv3 = this.listAllUrl.find(x => x.url == this.router.url && x.level == 3);
            if (findUrlLv3) this.listUrlLevel3 = this.listAllUrl.filter(x => x.parentId == findUrlLv3.parentId && this._permissionCheckerService.isGranted(x.permissionName));
        }
        this.router.events.pipe(
            filter(event => event instanceof NavigationEnd)
        )
            .subscribe(event => {
                this.currentUrl = event;
                let findUrlLv3 = this.listAllUrl.find(x => x.url == this.currentUrl?.url && x.level == 3);

                if (findUrlLv3) this.listUrlLevel3 = this.listAllUrl.filter(x => x.parentId == findUrlLv3.parentId && this._permissionCheckerService.isGranted(x.permissionName));
                else this.listUrlLevel3 = [];
            });
    }

    ngOnInit() {
        this.installationMode = UrlHelper.isInstallUrl(location.href);
        this.listAllUrl = [
            {id: 1, parentId: null, url: '/app/main/dashboard', name: 'Dashboard', level: 1, permissionName: ''},

            {id: 2, parentId: null, url: '/app/setting', name: 'Settings', level: 1, permissionName: ''},

            {id: 3, parentId: 2, url: '/app/setting/roles', name: 'RoleManager', level: 2, permissionName: ''},
            {id: 4, parentId: 2, url: '/app/admin/users', name: 'Users', level: 2, permissionName: ''},    
        ];
        this.getListUrlLevel2();
        this.index++;
    }
}
