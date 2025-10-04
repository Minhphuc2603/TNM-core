using System;
using System.Collections.Generic;
using Abp.Application.Services.Dto;

namespace WS.CategoryGroups.Dtos
{
    public class CategoryGroupDto : EntityDto<long>
    {
        public string Name { get; set; }
        public string Code { get; set; }
        public int SubsystemCount { get; set; }
        public List<int> SubsystemId { get; set; }
        public int SubsystemTempId { get; set; }
    }
}