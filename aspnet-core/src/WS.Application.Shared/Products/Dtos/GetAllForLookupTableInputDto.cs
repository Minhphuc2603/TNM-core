using Abp.Application.Services.Dto;

namespace WS.Products.Dtos
{
    public class GetAllForLookupTableInputDto : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }

        public long? CategoryId { get; set; }
    }
}