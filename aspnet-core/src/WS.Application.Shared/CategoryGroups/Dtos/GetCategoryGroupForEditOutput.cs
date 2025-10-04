using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace WS.CategoryGroups.Dtos
{
    public class GetCategoryGroupForEditOutput
    {
        public CreateOrEditCategoryGroupDto CategoryGroup { get; set; }

    }
}