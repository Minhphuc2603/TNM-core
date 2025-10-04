using System;
using Abp.Application.Services.Dto;


namespace WS.SystemParameters.Dtos
{
    public class SystemParameterDto : EntityDto<long>
    {
        public string Name { get; set; }

        public string Value { get; set; }

        public int? Type { get; set; }

        public bool? BoolValue { get; set; }

        public decimal? NumberValue { get; set; }

        public DateTime? DateValue { get; set; }

        public DateTime? DateTimeValue { get; set; }

        public TimeSpan? TimeValue { get; set; }

        public string DisplayName { get; set; }

        public string Description { get; set; }

        public int? OrdinalNumber { get; set; }
    }
}