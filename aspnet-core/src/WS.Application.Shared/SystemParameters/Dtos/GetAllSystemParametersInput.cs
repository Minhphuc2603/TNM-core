using Abp.Application.Services.Dto;
using System;

namespace WS.SystemParameters.Dtos
{
    public class GetAllSystemParametersInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }

    }
}