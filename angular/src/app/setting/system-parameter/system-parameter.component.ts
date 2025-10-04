import { Component, OnInit, ViewChild, Injector } from '@angular/core';
import { LazyLoadEvent } from 'primeng/api';
import { AppComponentBase } from '@shared/common/app-component-base';

import { Table } from 'primeng/table';
import { finalize } from 'rxjs/operators';
import { SystemParameterDto, SystemParametersServiceProxy } from '@shared/service-proxies/service-proxies';
import { DateTime } from 'luxon';
import { forEach } from 'lodash-es';

export class SystemParameterModel {
  name!: string | undefined;
  value!: string | undefined;
  type!: number | undefined;
  boolValue!: boolean | undefined;
  numberValue!: number | undefined;
  dateValue!: DateTime | undefined;
  dateTimeValue!: DateTime | undefined;
  timeValue!: string | undefined;
  displayName!: string | undefined;
  description!: string | undefined;
  ordinalNumber!: number | undefined;
  id!: number;
  isEdit!: boolean | false;
}

@Component({
  selector: 'app-system-parameter',
  templateUrl: './system-parameter.component.html',
  styleUrls: ['./system-parameter.component.css']
})
export class SystemParameterComponent extends AppComponentBase implements OnInit {
  @ViewChild('dataTable', { static: true }) dataTable: Table;

  colHeader = [];
  listOldData: Array<any> = [];

  saving: boolean = false;

  constructor(
    injector: Injector,
    private _systemParametersService: SystemParametersServiceProxy
  ) {
    super(injector);
  }

  ngOnInit(): void {
    this.colHeader = [
      { field: 'name', header: this.l('TypeParam'), textAlign: 'left', display: 'table-cell', colWith: '30%' },
      { field: 'value', header: this.l('Value'), textAlign: 'left', display: 'table-cell', colWith: '30%' },
      { field: 'description', header: this.l('Decription'), textAlign: 'left', display: 'table-cell', colWith: '' },
      { field: 'action', header: this.l('Actions'), textAlign: 'center', display: 'table-cell', colWith: '150px' }
    ];
  }

  getSystemParameters(event?: LazyLoadEvent) {
    this.primengTableHelper.showLoadingIndicator();
    this._systemParametersService
      .getAll()
      .pipe(finalize(() => this.primengTableHelper.hideLoadingIndicator()))
      .subscribe((result) => {
        result.items.forEach(item => {
          item.dateTimeValue = <any>(new Date(<any>item.dateTimeValue));
          item.dateValue = <any>(new Date(<any>item.dateValue));
        });

        this.primengTableHelper.records = result.items;
        this.primengTableHelper.totalRecordsCount = result.items.length;
        this.primengTableHelper.hideLoadingIndicator();
        this.listOldData = result.items;

      });
  }

  /*Chỉnh sửa*/
  onEdit(data: SystemParameterModel) {
    let currentEdit = Object.assign({}, data);
    let exists = this.listOldData.find(x => x.id == currentEdit.id);
    if (exists) exists = currentEdit;
    else this.listOldData = [...this.listOldData, currentEdit];

    data.isEdit = true;
  }

  /*Hủy chỉnh sửa*/
  cancelEdit(data: SystemParameterModel) {
    data.isEdit = false;
    this.primengTableHelper.records = this.primengTableHelper.records.map((item) => {
      if (item === data) {
        let oldData = this.listOldData.find(x => x.id == data.id);
        item = Object.assign({}, oldData);
      }

      return item;
    });
  }

  async changeParameter(rowData: SystemParameterDto) {
    // const input = new SystemParameterDto {
    //   id: rowData.id,
    //   name: rowData.name,
    //   type: rowData.type,
    //   value: rowData.value,
    //   boolValue: rowData.boolValue,
    //   numberValue: rowData.numberValue,
    //   dateValue: rowData.dateValue,
    //   dateTimeValue: rowData.dateTimeValue,
    //   timeValue: rowData.timeValue?.toString(),
    //   description: rowData.description,
    //   dis
    // }

    this.saving = true;
    this._systemParametersService
      .update(rowData)
      .pipe(finalize(() => (this.saving = false)))
      .subscribe(() => {
        this.notify.info(this.l('SavedSuccessfully'));
        this.getSystemParameters();
      });
  }

}
