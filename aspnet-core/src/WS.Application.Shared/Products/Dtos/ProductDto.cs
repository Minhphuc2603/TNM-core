using System;
using Abp.Application.Services.Dto;

namespace WS.Products.Dtos
{
    public class ProductDto : EntityDto<long>
    {
        public string Name { get; set; }

        public string Code { get; set; }

        public string Description { get; set; }

        public decimal Price { get; set; }

        public int Stock { get; set; }

        public int Status { get; set; }

        public long CategoryId { get; set; }

        public string CategoryName { get; set; }

        public string ImageUrl { get; set; }

        public decimal? CostPrice { get; set; }

        public string Unit { get; set; }

        public DateTime CreationTime { get; set; }

        public string StatusText { get; set; }
    }
}
