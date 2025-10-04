using WS.Categorys;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace WS.Products
{
    [Table("Products")]
    public class Product : Entity<long>
    {
        // public int? TenantId { get; set; }

        [Required]
        [StringLength(ProductConsts.MaxNameLength, MinimumLength = ProductConsts.MinNameLength)]
        public virtual string Name { get; set; }

        [Required]
        [StringLength(ProductConsts.MaxCodeLength, MinimumLength = ProductConsts.MinCodeLength)]
        public virtual string Code { get; set; }

        [StringLength(ProductConsts.MaxDescriptionLength)]
        public virtual string Description { get; set; }

        public virtual decimal Price { get; set; }

        public virtual int Stock { get; set; }

        public virtual int Status { get; set; } // 1: Active, 0: Inactive

        public virtual long CategoryId { get; set; }

        [ForeignKey("CategoryId")]
        public Category CategoryFk { get; set; }

        public virtual string ImageUrl { get; set; }

        public virtual decimal? CostPrice { get; set; }

        public virtual string Unit { get; set; } // Đơn vị: cái, kg, lít, etc.

        public virtual bool AllowDelete { get; set; } = true;

        public virtual bool AllowEdit { get; set; } = true;

        public virtual DateTime CreationTime { get; set; }

        public Product()
        {
            CreationTime = DateTime.Now;
            Status = 1; // Active by default
            Stock = 0;
            Price = 0;
        }
    }
}
