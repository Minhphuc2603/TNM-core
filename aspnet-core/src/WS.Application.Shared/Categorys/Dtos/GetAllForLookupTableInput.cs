using Abp.Application.Services.Dto;

namespace WS.Categorys.Dtos
{
    public class GetAllForLookupTableInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }
    }
}