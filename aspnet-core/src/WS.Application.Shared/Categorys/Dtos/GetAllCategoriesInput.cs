using Abp.Application.Services.Dto;
using System;

namespace WS.Categorys.Dtos
{
    public class GetAllCategoriesInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }

        public string NameFilter { get; set; }

        public string CodeFilter { get; set; }

        public string DescriptionFilter { get; set; }

        public int? MaxStatusFilter { get; set; }
        public int? MinStatusFilter { get; set; }

        public int? MaxTypeFilter { get; set; }
        public int? MinTypeFilter { get; set; }

        public int? MaxOrderFilter { get; set; }
        public int? MinOrderFilter { get; set; }

        public string CategoryGroupNameFilter { get; set; }

        public long CategoryGroupId { get; set; }

    }
}