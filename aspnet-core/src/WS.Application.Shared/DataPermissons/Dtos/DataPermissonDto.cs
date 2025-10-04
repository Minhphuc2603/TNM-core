using System;
using Abp.Application.Services.Dto;

namespace WS.DataPermissons.Dtos
{
    public class DataPermissonDto : EntityDto<long>
    {

        public long? OrganizationUnitId { get; set; }

    }
}