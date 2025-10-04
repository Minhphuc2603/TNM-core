using System;
using Abp.Application.Services.Dto;

namespace WS.CategoryGroupSubsystems.Dtos
{
    public class CategoryGroupSubsystemDto : EntityDto<long>
    {
        public int SubsystemId { get; set; }

        public long? CategoryGroupId { get; set; }

    }
}