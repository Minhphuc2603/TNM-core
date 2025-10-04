using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace WS.CategoryGroupSubsystems.Dtos
{
    public class GetCategoryGroupSubsystemForEditOutput
    {
        public CreateOrEditCategoryGroupSubsystemDto CategoryGroupSubsystem { get; set; }

        public string CategoryGroupName { get; set; }

    }
}