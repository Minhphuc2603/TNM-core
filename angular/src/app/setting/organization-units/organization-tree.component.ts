import { OnInit, Component, EventEmitter, Injector, Output, ViewChild } from '@angular/core';
import { AppComponentBase } from '@shared/common/app-component-base';
import {
    DataPermissonConsts,
    FindOrganizationUnitPermissionInput,
    ListResultDtoOfOrganizationUnitDto,
    MoveOrganizationUnitInput,
    OrganizationUnitDto,
    OrganizationUnitServiceProxy,
    RoleUnitConsts,
    UpdateOrganizationUnitInput,
    UpdateOrganizationUnitPermissionInput
} from '@shared/service-proxies/service-proxies';
import { filter as _filter, remove as _remove, forEach as _forEach } from 'lodash-es';
import { throwError } from 'rxjs';
import { catchError } from 'rxjs/operators';
import { finalize } from 'rxjs/operators';

import { IBasicOrganizationUnitInfo } from './basic-organization-unit-info';
import { CreateOrEditUnitModalComponent } from './create-or-edit-unit-modal.component';
import { IUserWithOrganizationUnit } from './user-with-organization-unit';
import { IUsersWithOrganizationUnit } from './users-with-organization-unit';
import { IRoleWithOrganizationUnit } from './role-with-organization-unit';
import { IRolesWithOrganizationUnit } from './roles-with-organization-unit';

import { TreeNode, MenuItem } from 'primeng/api';

import { ArrayToTreeConverterService } from '@shared/utils/array-to-tree-converter.service';
import { TreeDataHelperService } from '@shared/utils/tree-data-helper.service';
import { EntityTypeHistoryModalComponent } from '@app/shared/common/entityHistory/entity-type-history-modal.component';

export interface IOrganizationUnitOnTree extends IBasicOrganizationUnitInfo {
    id: number;
    parent: string | number;
    code: string;
    displayName: string;
    memberCount: number;
    roleCount: number;
    text: string;
    state: any;
}

export interface IOrganizationUnitOnEdit {
    id?: number;
    parentId?: number;
    displayName?: string;
    phone?: string;
    unitCode?: string;
    address?: string;
}

@Component({
    selector: 'organization-tree',
    templateUrl: './organization-tree.component.html',
})
export class OrganizationTreeComponent extends AppComponentBase implements OnInit {
    @Output() ouSelected = new EventEmitter<IBasicOrganizationUnitInfo>();

    @ViewChild('createOrEditOrganizationUnitModal', { static: true })
    createOrEditOrganizationUnitModal: CreateOrEditUnitModalComponent;
    @ViewChild('entityTypeHistoryModal', { static: true }) entityTypeHistoryModal: EntityTypeHistoryModalComponent;

    treeData: any;
    selectedOu: TreeNode;
    ouContextMenuItems: MenuItem[];
    canManageOrganizationUnits = false;

    _entityTypeFullName = 'Abp.Organizations.OrganizationUnit';

    data: TreeNode[];
    selectedNode: TreeNode;
    textDirectlyUnder = '';

    isEdit = false;
    active = false;
    saving = false;

    rolesUnit: RoleUnitConsts[] = [];
    seletectRoleUnit: any;

    organizationUnit: IOrganizationUnitOnEdit = {};

    treeDataPermissions: any;
    selectedPermissions: TreeNode[] = [];

    grantedPermissionRoleManagerIds: any;
    grantedPermissionRoleEmployeeIds: any;

    constructor(
        injector: Injector,
        private _organizationUnitService: OrganizationUnitServiceProxy,
        private _arrayToTreeConverterService: ArrayToTreeConverterService,
        private _treeDataHelperService: TreeDataHelperService
    ) {
        super(injector);
    }

    totalUnitCount = 0;

    ngOnInit(): void {
        this.canManageOrganizationUnits = this.isGranted(
            'Pages.Settings.OrganizationUnits.ManageOrganizationTree'
        );
        this.ouContextMenuItems = this.getContextMenuItems();
        this.getTreeDataFromServer();

        this.data = [{
            label: 'F.C Barcelona',
            expanded: true,
            children: [
                {
                    label: 'F.C Barcelona',
                    expanded: true,
                    children: [
                        {
                            label: 'Chelsea FC'
                        },
                        {
                            label: 'F.C. Barcelona'
                        }
                    ]
                },
                {
                    label: 'Real Madrid',
                    expanded: true,
                    children: [
                        {
                            label: 'Bayern Munich'
                        },
                        {
                            label: 'Real Madrid'
                        }
                    ]
                }
            ]
        }];

        
    }

    onNodeSelect(event) {
    }

    nodeSelect(event) {
        this.ouSelected.emit(<IBasicOrganizationUnitInfo>{
            id: event.node.data.id,
            displayName: event.node.data.displayName,
        });

        this.organizationUnit = event.node.data;

        this.textDirectlyUnder = this._treeDataHelperService.findNode(this.treeData, { data: { id: event.node.data.parentId } })?.label;

        this.setTreeData();
    }

    isDroppingBetweenTwoNodes(event: any): boolean {
        return event.originalEvent.target.nodeName === 'LI';
    }

    nodeDrop(event) {
        const input = new MoveOrganizationUnitInput();
        input.id = event.dragNode.data.id;
        let dropNodeDisplayName = '';

        if (this.isDroppingBetweenTwoNodes(event)) {
            //between two item
            input.newParentId = event.dropNode.parent ? event.dropNode.parent.data.id : null;
            dropNodeDisplayName = event.dropNode.parent ? event.dropNode.parent.data.displayName : this.l('Root');
        } else {
            input.newParentId = event.dropNode.data.id;
            dropNodeDisplayName = event.dropNode.data.displayName;
        }

        this.message.confirm(
            this.l('OrganizationUnitMoveConfirmMessage', event.dragNode.data.displayName, dropNodeDisplayName),
            this.l('AreYouSure'),
            (isConfirmed) => {
                if (isConfirmed) {
                    this._organizationUnitService
                        .moveOrganizationUnit(input)
                        .pipe(
                            catchError((error) => {
                                this.revertDragDrop();
                                return throwError(error);
                            })
                        )
                        .subscribe(() => {
                            this.notify.success(this.l('SuccessfullyMoved'));
                            this.reload();
                        });
                } else {
                    this.revertDragDrop();
                }
            }
        );
    }

    revertDragDrop() {
        this.reload();
    }

    reload(): void {
        this.getTreeDataFromServer();
    }

    private getTreeDataFromServer(): void {
        let self = this;
        this._organizationUnitService.getOrganizationUnits().subscribe((result: ListResultDtoOfOrganizationUnitDto) => {
            this.totalUnitCount = result.items.length;
            this.treeData = this._arrayToTreeConverterService.createTree(
                result.items,
                'parentId',
                'id',
                null,
                'children',
                [
                    {
                        target: 'label',
                        targetFunction(item) {
                            return item.displayName;
                        },
                    },
                    {
                        target: 'expandedIcon',
                        value: 'fa fa-folder-open text-warning',
                    },
                    {
                        target: 'collapsedIcon',
                        value: 'fa fa-folder text-warning',
                    },
                    {
                        target: 'selectable',
                        value: true,
                    },
                    {
                        target: 'memberCount',
                        targetFunction(item) {
                            return item.memberCount;
                        },
                    },
                    {
                        target: 'roleCount',
                        targetFunction(item) {
                            return item.roleCount;
                        },
                    },
                    {
                        target: 'expanded',
                        value: true,
                    },
                ]
            );
        });
    }

    private isEntityHistoryEnabled(): boolean {
        let customSettings = (abp as any).custom;
        return (
            customSettings.EntityHistory &&
            customSettings.EntityHistory.isEnabled &&
            _filter(
                customSettings.EntityHistory.enabledEntities,
                (entityType) => entityType === this._entityTypeFullName
            ).length === 1
        );
    }

    private getContextMenuItems(): any[] {
        const canManageOrganizationTree = this.isGranted(
            'Pages.Settings.OrganizationUnits.ManageOrganizationTree'
        );

        let items = [
            {
                label: this.l('Edit'),
                disabled: !canManageOrganizationTree,
                command: (event) => {
                    this.createOrEditOrganizationUnitModal.show({
                        id: this.selectedOu.data.id,
                        displayName: this.selectedOu.data.displayName,
                    });
                },
            },
            {
                label: this.l('AddSubUnit'),
                disabled: !canManageOrganizationTree,
                command: () => {
                    this.addUnit();
                },
            },
            {
                label: this.l('Delete'),
                disabled: !canManageOrganizationTree,
                command: () => {
                    this.message.confirm(
                        this.l('OrganizationUnitDeleteWarningMessage', this.selectedOu.data.displayName),
                        this.l('AreYouSure'),
                        (isConfirmed) => {
                            if (isConfirmed) {
                                this._organizationUnitService
                                    .deleteOrganizationUnit(this.selectedOu.data.id)
                                    .subscribe(() => {
                                        this.deleteUnit(this.selectedOu.data.id);
                                        this.notify.success(this.l('SuccessfullyDeleted'));
                                        this.selectedOu = null;
                                        this.reload();
                                        this.ouSelected.emit(null);
                                    });
                            }
                        }
                    );
                },
            },
        ];

        if (this.isEntityHistoryEnabled()) {
            items.push({
                label: this.l('History'),
                disabled: false,
                command: (event) => {
                    this.entityTypeHistoryModal.show({
                        entityId: this.selectedOu.data.id.toString(),
                        entityTypeFullName: this._entityTypeFullName,
                        entityTypeDescription: this.selectedOu.data.displayName,
                    });
                },
            });
        }

        return items;
    }

    addUnit(): void {
        if(!this.selectedOu && this.totalUnitCount > 0) {
            this.notify.warn(this.l('NotSelectedUnit'));
            return;
        }
        let parentId = this.selectedOu?.data?.id;
        this.createOrEditOrganizationUnitModal.show({
            parentId: parentId,
        });
    }

    unitCreated(ou: OrganizationUnitDto): void {
        this.reload();
        // if (ou.parentId) {
        //     let unit = this._treeDataHelperService.findNode(this.treeData, { data: { id: ou.parentId } });
        //     if (!unit) {
        //         return;
        //     }

        //     unit.children.push({
        //         label: ou.displayName,
        //         expandedIcon: 'fa fa-folder-open text-warning',
        //         collapsedIcon: 'fa fa-folder text-warning',
        //         selected: true,
        //         children: [],
        //         data: ou,
        //         memberCount: ou.memberCount,
        //         roleCount: ou.roleCount,
        //         expanded: true
        //     });
        // } else {
        //     this.treeData.push({
        //         label: ou.displayName,
        //         expandedIcon: 'fa fa-folder-open text-warning',
        //         collapsedIcon: 'fa fa-folder text-warning',
        //         selected: true,
        //         children: [],
        //         data: ou,
        //         memberCount: ou.memberCount,
        //         roleCount: ou.roleCount,
        //         expanded: true
        //     });
        // }

        // this.totalUnitCount += 1;
    }

    deleteUnit(id) {
        let node = this._treeDataHelperService.findNode(this.treeData, { data: { id: id } });
        if (!node) {
            return;
        }

        if (!node.data.parentId) {
            _remove(this.treeData, {
                data: {
                    id: id,
                },
            });
        }

        let parentNode = this._treeDataHelperService.findNode(this.treeData, { data: { id: node.data.parentId } });
        if (!parentNode) {
            return;
        }

        _remove(parentNode.children, {
            data: {
                id: id,
            },
        });
    }

    editUnit() {
        this.isEdit = true;
    }

    updateUnit() {
        const updateInput = new UpdateOrganizationUnitInput();
        updateInput.id = this.organizationUnit.id;
        updateInput.displayName = this.organizationUnit.displayName;
        updateInput.phone = this.organizationUnit.phone;
        updateInput.unitCode = this.organizationUnit.unitCode;
        updateInput.address = this.organizationUnit.address;

        this.saving = true;
        this._organizationUnitService
            .updateOrganizationUnit(updateInput)
            .pipe(finalize(() => (this.saving = false)))
            .subscribe((result: OrganizationUnitDto) => {
                this.notify.info(this.l('SavedSuccessfully'));
                this.unitUpdated(result);
            });
    }

    close() {

    }

    selectRole(id) {
        this.seletectRoleUnit = id;

        this.setSelectedNodes()
    }

    setTreeData() {
        const input = new FindOrganizationUnitPermissionInput();
        input.organizationUnitId = this.organizationUnit.id;

        this._organizationUnitService.findPermissionData(input).subscribe((result) => {
            this.rolesUnit = result.roleUnits;
            this.seletectRoleUnit = result.roleUnits[0].id;

            this.treeDataPermissions = this._arrayToTreeConverterService.createTree(
                result.permissions,
                'parentId',
                'id',
                0,
                'children',
                [
                    {
                        target: 'labelTranslate',
                        source: 'code',
                    },
                    {
                        target: 'expanded',
                        value: true,
                    },
                ]
            );

            this.grantedPermissionRoleManagerIds = result.grantedPermissionRoleManagerIds;
            this.grantedPermissionRoleEmployeeIds = result.grantedPermissionRoleEmployeeIds;

            this.setSelectedNodes();
        });
        
        
    }

    setSelectedNodes() {
        this.selectedPermissions = [];

        let grantedPermissionRoleId = (this.seletectRoleUnit == 2) ? this.grantedPermissionRoleEmployeeIds : this.grantedPermissionRoleManagerIds;

        _forEach(grantedPermissionRoleId, (permission) => {
            let item = this._treeDataHelperService.findNode(this.treeDataPermissions, { data: { id: permission } });
            if (item) {
                this.selectedPermissions.push(item);
            }
        });
    }

    saveTreeRole() {
        const updateRole = new UpdateOrganizationUnitPermissionInput;
        updateRole.roleUnitId = this.seletectRoleUnit;
        updateRole.organizationUnitId = this.organizationUnit.id;
        updateRole.grantedPermissionIds = this.selectedPermissions.map(x => x.data.id);

        this.saving = true;
        this._organizationUnitService
            .updateOrganizationUnitPermission(updateRole)
            .pipe(finalize(() => (this.saving = false)))
            .subscribe((result) => {
                this.notify.info(this.l('SavedSuccessfully'));
            });
    }

    unitUpdated(ou: OrganizationUnitDto): void {
        let item = this._treeDataHelperService.findNode(this.treeData, { data: { id: ou.id } });
        if (!item) {
            return;
        }

        item.data.displayName = ou.displayName;
        item.label = ou.displayName;
        item.memberCount = ou.memberCount;
        item.roleCount = ou.roleCount;
    }

    membersAdded(data: IUsersWithOrganizationUnit): void {
        this.incrementMemberCount(data.ouId, data.userIds.length);
    }

    memberRemoved(data: IUserWithOrganizationUnit): void {
        this.incrementMemberCount(data.ouId, -1);
    }

    incrementMemberCount(ouId: number, incrementAmount: number): void {
        let item = this._treeDataHelperService.findNode(this.treeData, { data: { id: ouId } });
        item.data.memberCount += incrementAmount;
        item.memberCount = item.data.memberCount;
    }

    rolesAdded(data: IRolesWithOrganizationUnit): void {
        this.incrementRoleCount(data.ouId, data.roleIds.length);
    }

    roleRemoved(data: IRoleWithOrganizationUnit): void {
        this.incrementRoleCount(data.ouId, -1);
    }

    incrementRoleCount(ouId: number, incrementAmount: number): void {
        let item = this._treeDataHelperService.findNode(this.treeData, { data: { id: ouId } });
        item.data.roleCount += incrementAmount;
        item.roleCount = item.data.roleCount;
    }
}
