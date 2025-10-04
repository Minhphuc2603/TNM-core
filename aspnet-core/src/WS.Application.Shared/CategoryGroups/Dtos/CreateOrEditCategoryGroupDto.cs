using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace WS.CategoryGroups.Dtos
{
    public class CreateOrEditCategoryGroupDto : EntityDto<long?>
    {

        [Required]
        [StringLength(CategoryGroupConsts.MaxNameLength, MinimumLength = CategoryGroupConsts.MinNameLength)]
        public string Name { get; set; }

    }
}