using Abp.Application.Services.Dto;

namespace WS.CategoryGroups.Dtos
{
    public class GetAllForLookupTableInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }
    }
}