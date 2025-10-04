using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using WS.Products;

namespace WS.Products.Dtos
{
    public class CreateUpdateProductDto : EntityDto<long?>
    {
        [Required]
        [StringLength(ProductConsts.MaxNameLength, MinimumLength = ProductConsts.MinNameLength)]
        public string Name { get; set; }

        [Required]
        [StringLength(ProductConsts.MaxCodeLength, MinimumLength = ProductConsts.MinCodeLength)]
        public string Code { get; set; }

        [StringLength(ProductConsts.MaxDescriptionLength)]  
        public string Description { get; set; }
        [Required]
        [Range(0, double.MaxValue)]
        public decimal Price {get; set; }

        [Range(0, int.MaxValue)]
        public int Stock {get; set;}

        public int Status {get; set;}

        [Required]
        public long CategoryId {get; set;}
        [StringLength(ProductConsts.MaxImageUrlLength)]
        public string ImageUrl {get; set;}

        public decimal? CostPrice {get; set;}

        [StringLength(ProductConsts.MaxUnitLength)]
        public string Unit {get; set;}

        public bool AllowDelete {get; set;} = true;

        public bool AllowEdit {get; set;} = true;

        public DateTime CreationTime {get; set;} = DateTime.Now;
    }
}