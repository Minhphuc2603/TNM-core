using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace WS.DataPermissons.Dtos
{
    public class GetDataPermissonForEditOutput
    {
        public CreateOrEditDataPermissonDto DataPermisson { get; set; }

        public string OrganizationUnitDisplayName { get; set; }

    }
}