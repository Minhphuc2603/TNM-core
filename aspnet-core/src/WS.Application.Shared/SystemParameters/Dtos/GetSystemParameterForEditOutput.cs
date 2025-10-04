using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace WS.SystemParameters.Dtos
{
    public class GetSystemParameterForEditOutput
    {
        public CreateOrEditSystemParameterDto SystemParameter { get; set; }

    }
}