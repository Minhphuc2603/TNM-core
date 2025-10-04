using Abp.Application.Services.Dto;

namespace WS.DataPermissons.Dtos
{
    public class GetAllForLookupTableInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }
    }
}