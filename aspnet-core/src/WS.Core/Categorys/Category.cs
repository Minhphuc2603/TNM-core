using WS.CategoryGroups;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace WS.Categorys
{
    [Table("Categories")]
    public class Category : Entity<long>, IMayHaveTenant
    {
        public int? TenantId { get; set; }

        [Required]
        [StringLength(CategoryConsts.MaxNameLength, MinimumLength = CategoryConsts.MinNameLength)]
        public virtual string Name { get; set; }

        [Required]
        [StringLength(CategoryConsts.MaxCodeLength, MinimumLength = CategoryConsts.MinCodeLength)]
        public virtual string Code { get; set; }

        [StringLength(CategoryConsts.MaxDescriptionLength, MinimumLength = CategoryConsts.MinDescriptionLength)]
        public virtual string Description { get; set; }

        public virtual int Status { get; set; }

        public virtual int Type { get; set; }

        public virtual int Order { get; set; }

        public virtual bool AllowDelete { get; set; }

        public virtual bool AllowEdit { get; set; }

        public virtual long CategoryGroupId { get; set; }

        [ForeignKey("CategoryGroupId")]
        public CategoryGroup CategoryGroupFk { get; set; }

    }
}