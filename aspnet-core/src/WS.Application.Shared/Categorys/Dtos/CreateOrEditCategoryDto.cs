using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace WS.Categorys.Dtos
{
    public class CreateOrEditCategoryDto : EntityDto<long?>
    {

        [Required]
        [StringLength(CategoryConsts.MaxNameLength, MinimumLength = CategoryConsts.MinNameLength)]
        public string Name { get; set; }

        [Required]
        [StringLength(CategoryConsts.MaxCodeLength, MinimumLength = CategoryConsts.MinCodeLength)]
        public string Code { get; set; }

        public int Order { get; set; }

        public int Type { get; set; }

        public long CategoryGroupId { get; set; }

        public bool AllowEdit { get; set; } = true;

        public bool AllowDelete { get; set; } = true;

    }
}