using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using WS.SystemParameters.Dtos;
using WS.Dto;
using Abp.Application.Services.Dto;
using WS.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;
using Abp.UI;
using WS.Storage;
using Abp;

namespace WS.SystemParameters
{
    [AbpAuthorize(AppPermissions.Pages_Settings_SystemParameters)]
    public class SystemParametersAppService : WSAppServiceBase, ISystemParametersAppService
    {
        private readonly IRepository<SystemParameter, long> _systemParameterRepository;

        public SystemParametersAppService(IRepository<SystemParameter, long> systemParameterRepository)
        {
            _systemParameterRepository = systemParameterRepository;

        }

        public async Task<ListResultDto<SystemParameterDto>> GetAll()
        {
            var systemParameters = await _systemParameterRepository.GetAll()
                .Where(x => x.TenantId == AbpSession.TenantId)
                .Select(x => new SystemParameterDto
                {
                    Id= x.Id,
                    Name = x.Name,
                    Value = x.Value,
                    NumberValue = x.NumberValue,
                    BoolValue = x.BoolValue,
                    DateTimeValue = x.DateTimeValue,
                    DateValue = x.DateValue != null ? x.DateValue.Value.ToDateTime(TimeOnly.MinValue) : null,
                    TimeValue = x.TimeValue != null ? x.TimeValue.Value.ToTimeSpan() : null,
                    DisplayName= x.DisplayName,
                    Description = x.Description,
                    OrdinalNumber= x.OrdinalNumber,
                    Type= x.Type,
                })
                .OrderBy(x => x.OrdinalNumber)
                .ToListAsync();

            return new ListResultDto<SystemParameterDto>(systemParameters);

        }

        //[AbpAuthorize(AppPermissions.Pages_SystemParameters_Edit)]
        public virtual async Task Update(SystemParameterDto input)
        {
            var sp = await _systemParameterRepository.FirstOrDefaultAsync((long)input.Id);

            sp.Value = input.Value;
            sp.BoolValue = input.BoolValue;
            sp.NumberValue = input.NumberValue;
            sp.DateValue = input.DateValue != null ? DateOnly.FromDateTime(input.DateValue.Value) : null;
            sp.DateTimeValue = input.DateTimeValue;
            sp.TimeValue = input.TimeValue != null ? TimeOnly.FromTimeSpan(input.TimeValue.Value) : null;
            sp.Description = input.Description;

            switch (input.Type)
            {
                case 1:
                    sp.BoolValue = null;
                    sp.NumberValue = null;
                    sp.DateValue = null;
                    sp.DateTimeValue = null;
                    sp.TimeValue = null;

                    break;

                case 2:
                    sp.Value = null;
                    sp.NumberValue = null;
                    sp.DateValue = null;
                    sp.DateTimeValue = null;
                    sp.TimeValue = null;

                    break;

                case 3:
                    sp.Value = null;
                    sp.BoolValue = null;
                    sp.DateValue = null;
                    sp.DateTimeValue = null;
                    sp.TimeValue = null;

                    break;

                case 4:
                    sp.Value = null;
                    sp.BoolValue = null;
                    sp.NumberValue = null;
                    sp.DateTimeValue = null;
                    sp.TimeValue = null;

                    break;

                case 5:
                    sp.Value = null;
                    sp.BoolValue = null;
                    sp.NumberValue = null;
                    sp.DateValue = null;
                    sp.TimeValue = null;

                    break;

                case 6:
                    sp.Value = null;
                    sp.BoolValue = null;
                    sp.NumberValue = null;
                    sp.DateValue = null;
                    sp.DateTimeValue = null;

                    break;

                default:
                    break;
            }

            await _systemParameterRepository.UpdateAsync(sp);



        }

    }
}