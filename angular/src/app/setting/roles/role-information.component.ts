import { Component, Injector, ViewChild, OnInit } from '@angular/core';
import { AppComponentBase } from '@shared/common/app-component-base';
import {
    RoleListDto,
    RoleServiceProxy,
    GetRolesInput
} from '@shared/service-proxies/service-proxies';
import { Table } from 'primeng/table';
import { CreateOrEditRoleModalComponent } from './create-or-edit-role-modal.component';
import { EntityTypeHistoryModalComponent } from '@app/shared/common/entityHistory/entity-type-history-modal.component';
import { filter as _filter } from 'lodash-es';
import { finalize } from 'rxjs/operators';
import { ActivatedRoute, Router } from '@angular/router';
import { PermissionTreeModalComponent } from '../../admin/shared/permission-tree-modal.component';
import { Paginator } from 'primeng/paginator';
import { LazyLoadEvent } from 'primeng/api';

@Component({
    templateUrl: './role-information.component.html',
})
export class RoleInformationComponent extends AppComponentBase implements OnInit {
    @ViewChild('createOrEditRoleModal', { static: true }) createOrEditRoleModal: CreateOrEditRoleModalComponent;
    @ViewChild('entityTypeHistoryModal', { static: true }) entityTypeHistoryModal: EntityTypeHistoryModalComponent;
    @ViewChild('dataTable', { static: true }) dataTable: Table;
    @ViewChild('paginator', { static: true }) paginator: Paginator;
    @ViewChild('permissionFilterTreeModal', { static: true }) permissionFilterTreeModal: PermissionTreeModalComponent;

    _entityTypeFullName = 'WS.Authorization.Roles.Role';
    entityHistoryEnabled = false;

    colHeader = [];
    roleId: any;
    roleName = '';
    filterText: any;

    constructor(injector: Injector, private _roleService: RoleServiceProxy, public route: ActivatedRoute, private _router: Router) {
        super(injector);
        this.route.params.subscribe(params => {
            if (params['Id']) {
              this.roleId = Number(params['Id']);
            }
          });
    }

    ngOnInit(): void {
        this.colHeader = [
            { field: 'stt', header: '#', textAlign: 'center', display: 'table-cell', colWith: '50px' },
            { field: 'userName', header: this.l('UserName'), textAlign: 'left', display: 'table-cell', colWith: '30%' },
            { field: 'name', header: this.l('FullName'), textAlign: 'left', display: 'table-cell', colWith: '30%' },
            { field: 'unitName', header: this.l('Department'), textAlign: 'left', display: 'table-cell', colWith: '' }
        ];

        this.setIsEntityHistoryEnabled();
    }

    private setIsEntityHistoryEnabled(): void {
        let customSettings = (abp as any).custom;
        this.entityHistoryEnabled =
            customSettings.EntityHistory &&
            customSettings.EntityHistory.isEnabled &&
            _filter(
                customSettings.EntityHistory.enabledEntities,
                (entityType) => entityType === this._entityTypeFullName
            ).length === 1;
    }

    getListUserRole(event?: LazyLoadEvent): void {
        if (this.primengTableHelper.shouldResetPaging(event)) {
            this.paginator.changePage(0);

            return;
        }

        this.primengTableHelper.showLoadingIndicator();

        this._roleService
            .getListUserRole(
                this.roleId, 
                this.filterText,
                this.primengTableHelper.getSorting(this.dataTable),
                this.primengTableHelper.getMaxResultCount(this.paginator, event),
                this.primengTableHelper.getSkipCount(this.paginator, event))
            .pipe(finalize(() => this.primengTableHelper.hideLoadingIndicator()))
            .subscribe((result) => {
                this.roleName = result.roleName;
                this.primengTableHelper.records = result.listUser.items;
                this.primengTableHelper.totalRecordsCount = result.listUser.totalCount;
                this.primengTableHelper.hideLoadingIndicator();
            });
    }

    back(): void {
        this._router.navigate(['/app/admin/roles']);
    }

    showHistory(role: RoleListDto): void {
        this.entityTypeHistoryModal.show({
            entityId: role.id.toString(),
            entityTypeFullName: this._entityTypeFullName,
            entityTypeDescription: role.displayName,
        });
    }

    addOn(Id) {

    }
}
