using Abp.Application.Services.Dto;

namespace WS.SystemParameters.Dtos
{
    public class GetAllForLookupTableInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }
    }
}