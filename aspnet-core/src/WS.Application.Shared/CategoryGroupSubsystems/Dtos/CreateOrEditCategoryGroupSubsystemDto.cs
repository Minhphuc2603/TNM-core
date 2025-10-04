using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace WS.CategoryGroupSubsystems.Dtos
{
    public class CreateOrEditCategoryGroupSubsystemDto
    {
        public int SubsystemId { get; set; }

        public long? CategoryGroupId { get; set; }
    }
}