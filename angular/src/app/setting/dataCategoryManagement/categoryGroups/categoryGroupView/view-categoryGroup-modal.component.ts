import { AppConsts } from '@shared/AppConsts';
import { Component, ViewChild, Injector, Output, EventEmitter, Input } from '@angular/core';
import { ModalDirective } from 'ngx-bootstrap/modal';
import { GetCategoryGroupForViewDto, CategoryGroupDto, SubsystemsConsts } from '@shared/service-proxies/service-proxies';
import { AppComponentBase } from '@shared/common/app-component-base';

@Component({
    selector: 'viewCategoryGroupModal',
    templateUrl: './view-categoryGroup-modal.component.html',
    styleUrls: ['./view-categoryGroup-modal.component.less'],
})
export class ViewCategoryGroupModalComponent extends AppComponentBase {
    @ViewChild('createOrEditModal', { static: true }) modal: ModalDirective;
    @Output() modalSave: EventEmitter<any> = new EventEmitter<any>();
    @Input() listSubsystem: SubsystemsConsts[];
    
    active = false;
    saving = false;

    item: GetCategoryGroupForViewDto;
    subsystemSelected: Array<any> = []

    constructor(injector: Injector) {
        super(injector);
        this.item = new GetCategoryGroupForViewDto();
        this.item.categoryGroup = new CategoryGroupDto();
    }

    show(item: GetCategoryGroupForViewDto): void {
        this.item = item;
        this.subsystemSelected = this.listSubsystem.filter(x =>  item.categoryGroup.subsystemId.includes(x.id))
        this.active = true;
        this.modal.show();
    }

    close(): void {
        this.active = false;
        this.modal.hide();
    }
}
