using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using WS.SystemParameters.Dtos;
using WS.Dto;

namespace WS.SystemParameters
{
    public interface ISystemParametersAppService : IApplicationService
    {
        Task<ListResultDto<SystemParameterDto>> GetAll();

        Task Update(SystemParameterDto input);

    }
}