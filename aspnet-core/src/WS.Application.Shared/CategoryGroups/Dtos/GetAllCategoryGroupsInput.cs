using Abp.Application.Services.Dto;
using System;

namespace WS.CategoryGroups.Dtos
{
    public class GetAllCategoryGroupsInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }

        public string NameFilter { get; set; }

    }
}