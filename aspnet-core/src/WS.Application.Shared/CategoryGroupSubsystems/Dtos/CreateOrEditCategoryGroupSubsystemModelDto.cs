using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace WS.CategoryGroupSubsystems.Dtos
{
    public class CreateOrEditCategoryGroupSubsystemModelInput
    {
        public int SubsystemId { get; set; }

        public CreateOrEditCategoryGroupSubsystemDto CreateOrEditCategoryGroupSubsystemModelDto { get; set; }

    }
}