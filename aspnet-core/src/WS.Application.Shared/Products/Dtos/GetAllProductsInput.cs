using Abp.Application.Services.Dto;

namespace WS.Products.Dtos
{
    public class GetAllProductsInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }
        public string NameFilter { get; set; }
        public string CodeFilter { get; set; }
        public string DescriptionFilter { get; set; }
        public decimal? MaxPriceFilter { get; set; }
        public decimal? MinPriceFilter { get; set; }
        public int? MaxStockFilter { get; set; }
        public int? MinStockFilter { get; set; }
        public int? MaxStatusFilter { get; set; }
        public int? MinStatusFilter { get; set; }
        public string CategoryNameFilter { get; set; }
        public long? CategoryId { get; set; }
        public string UnitFilter { get; set; }
    }
}


