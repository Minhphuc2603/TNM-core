using Abp.Application.Services.Dto;
using System;

namespace WS.CategoryGroupSubsystems.Dtos
{
    public class GetAllCategoryGroupSubsystemsInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }

        public int? MaxSubsystemIdFilter { get; set; }
        public int? MinSubsystemIdFilter { get; set; }

        public string CategoryGroupNameFilter { get; set; }

    }
}