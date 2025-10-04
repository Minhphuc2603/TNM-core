using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace WS.Categorys.Dtos
{
    public class GetCategoryForEditOutput
    {
        public CreateOrEditCategoryDto Category { get; set; }

        public string CategoryGroupName { get; set; }

    }
}