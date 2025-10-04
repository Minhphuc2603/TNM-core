using Abp.Application.Services.Dto;

namespace WS.CategoryGroup_Subsystems.Dtos
{
    public class GetAllForLookupTableInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }
    }
}