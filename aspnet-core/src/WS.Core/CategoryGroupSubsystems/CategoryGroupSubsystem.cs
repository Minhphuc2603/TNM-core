using WS.CategoryGroups;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;
using System.Collections.Generic;

namespace WS.CategoryGroupSubsystems
{
    [Table("CategoryGroupSubsystems")]
    public class CategoryGroupSubsystem : Entity<long>, IMayHaveTenant
    {
        public int? TenantId { get; set; }

        public virtual int SubsystemId { get; set; }

        public virtual long? CategoryGroupId { get; set; }

        [ForeignKey("CategoryGroupId")]
        public CategoryGroup CategoryGroupFk { get; set; }


    }
}