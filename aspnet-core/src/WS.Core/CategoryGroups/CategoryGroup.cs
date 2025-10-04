using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;
using System.Collections.Generic;

namespace WS.CategoryGroups
{
    [Table("CategoryGroups")]
    public class CategoryGroup : Entity<long>, IMayHaveTenant
    {
        public int? TenantId { get; set; }

        [Required]
        [StringLength(CategoryGroupConsts.MaxNameLength, MinimumLength = CategoryGroupConsts.MinNameLength)]
        public virtual string Name { get; set; }

        [Required]
        [StringLength(CategoryGroupConsts.MaxCodeLength, MinimumLength = CategoryGroupConsts.MinCodeLength)]
        public virtual string Code { get; set; }

        public virtual List<WS.CategoryGroupSubsystems.CategoryGroupSubsystem> CategoryGroupSubsystems { get; set; }
    }
}