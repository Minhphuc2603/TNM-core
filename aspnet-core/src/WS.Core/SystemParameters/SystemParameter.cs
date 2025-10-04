using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace WS.SystemParameters
{
    [Table("SystemParameters")]
    public class SystemParameter : Entity<long>, IMayHaveTenant
    {
        public int? TenantId { get; set; }

        public virtual string Name { get; set; }

        public virtual string Value { get; set; }

        public virtual int? Type { get; set; }

        public virtual bool? BoolValue { get; set; }

        public virtual decimal? NumberValue { get; set; }

        public virtual DateOnly? DateValue { get; set; }

        public virtual DateTime? DateTimeValue { get; set; }

        public virtual TimeOnly? TimeValue { get; set; }

        public virtual string DisplayName { get; set; }

        public virtual string Description { get; set; }

        public virtual int? OrdinalNumber { get; set; }

    }
}