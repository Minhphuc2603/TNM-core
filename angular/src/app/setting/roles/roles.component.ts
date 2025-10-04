import { Component, Injector, ViewChild, OnInit } from '@angular/core';
import { AppComponentBase } from '@shared/common/app-component-base';
import {
    RoleListDto,
    RoleServiceProxy,
    PermissionServiceProxy,
    FlatPermissionDto,
    GetRolesInput,
} from '@shared/service-proxies/service-proxies';
import { Table } from 'primeng/table';
import { CreateOrEditRoleModalComponent } from './create-or-edit-role-modal.component';
import { EntityTypeHistoryModalComponent } from '@app/shared/common/entityHistory/entity-type-history-modal.component';
import { filter as _filter } from 'lodash-es';
import { finalize } from 'rxjs/operators';
import { ActivatedRoute, Router } from '@angular/router';
import { PermissionTreeModalComponent } from '../../admin/shared/permission-tree-modal.component';

import { DomSanitizer, SafeHtml, SafeStyle, SafeScript, SafeUrl, SafeResourceUrl } from '@angular/platform-browser';

@Component({
    templateUrl: './roles.component.html',
})
export class RolesComponent extends AppComponentBase implements OnInit {
    @ViewChild('createOrEditRoleModal', { static: true }) createOrEditRoleModal: CreateOrEditRoleModalComponent;
    @ViewChild('entityTypeHistoryModal', { static: true }) entityTypeHistoryModal: EntityTypeHistoryModalComponent;
    @ViewChild('dataTable', { static: true }) dataTable: Table;
    @ViewChild('permissionFilterTreeModal', { static: true }) permissionFilterTreeModal: PermissionTreeModalComponent;

    _entityTypeFullName = 'WS.Authorization.Roles.Role';
    entityHistoryEnabled = false;

    colHeader = [];

    constructor(injector: Injector, private _roleService: RoleServiceProxy, private _router: Router, protected sanitizer: DomSanitizer) {
        super(injector);
    }

    ngOnInit(): void {
        this.colHeader = [
            { field: 'displayName', header: this.l('RoleName'), textAlign: 'left', display: 'table-cell', colWith: '30%' },
            { field: 'description', header: this.l('RoleDescription'), textAlign: 'left', display: 'table-cell', colWith: '' },
            { field: 'countUsage', header: this.l('Using'), textAlign: 'left', display: 'table-cell', colWith: '15%' },
            { field: 'action', header: this.l('Actions'), textAlign: 'center', display: 'table-cell', colWith: '15%' }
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

    getRoles(): void {
        this.primengTableHelper.showLoadingIndicator();
        // let selectedPermissions = this.permissionFilterTreeModal.getSelectedPermissions();
        let selectedPermissions = [];

        this._roleService
            .getRoles(new GetRolesInput({ permissions: selectedPermissions }))
            .pipe(finalize(() => this.primengTableHelper.hideLoadingIndicator()))
            .subscribe((result) => {
                this.primengTableHelper.records = result.items;
                this.primengTableHelper.totalRecordsCount = result.items.length;
                this.primengTableHelper.hideLoadingIndicator();
            });
    }

    goToDetail(Id) {
        this._router.navigate(['/app/admin/roles/role-information', {Id: Id}]);
    }

    createRole(): void {
        this.createOrEditRoleModal.show();
    }

    showHistory(role: RoleListDto): void {
        this.entityTypeHistoryModal.show({
            entityId: role.id.toString(),
            entityTypeFullName: this._entityTypeFullName,
            entityTypeDescription: role.displayName,
        });
    }

    deleteRole(role: RoleListDto): void {
        let self = this;
        self.message.confirm(
            self.l('RoleDeleteWarningMessage', role.displayName),
            this.l('AreYouSure'),
            (isConfirmed) => {
                if (isConfirmed) {
                    this._roleService.deleteRole(role.id).subscribe(() => {
                        this.getRoles();
                        abp.notify.success(this.l('SuccessfullyDeleted'));
                    });
                }
            }
        );
    }
}
