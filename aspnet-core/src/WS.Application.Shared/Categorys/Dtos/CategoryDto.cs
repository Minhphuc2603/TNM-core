using System;
using Abp.Application.Services.Dto;

namespace WS.Categorys.Dtos
{
    public class CategoryDto : EntityDto<long>
    {
        public string Name { get; set; }

        public string Code { get; set; }

        public string Description { get; set; }

        public int Status { get; set; }

        public int Type { get; set; }

        public int Order { get; set; }

        public bool AllowDelete { get; set; }

        public bool AllowEdit { get; set; }

        public long CategoryGroupId { get; set; }

        public Boolean TypeBoolean{ get; set; }

    }
}