using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace WS.DataPermissons.Dtos
{
    public class CreateOrEditDataPermissonDto : EntityDto<long?>
    {

        public int RoleUnitId { get; set; }

        public long PermissionDataId { get; set; }

        public long? OrganizationUnitId { get; set; }

    }
}