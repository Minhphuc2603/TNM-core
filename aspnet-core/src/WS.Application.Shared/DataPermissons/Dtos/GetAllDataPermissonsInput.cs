using Abp.Application.Services.Dto;
using System;

namespace WS.DataPermissons.Dtos
{
    public class GetAllDataPermissonsInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }

        public string OrganizationUnitDisplayNameFilter { get; set; }

    }
}