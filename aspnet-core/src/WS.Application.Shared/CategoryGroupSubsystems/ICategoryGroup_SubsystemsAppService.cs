using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using WS.CategoryGroupSubsystems.Dtos;
using WS.Dto;
using System.Collections.Generic;

namespace WS.CategoryGroupSubsystems
{
    public interface ICategoryGroupSubsystemsAppService : IApplicationService
    {
        Task<PagedResultDto<GetCategoryGroupSubsystemForViewDto>> GetAll(GetAllCategoryGroupSubsystemsInput input);

        Task<GetCategoryGroupSubsystemForEditOutput> GetCategoryGroup_SubsystemForEdit(EntityDto<long> input);

        Task CreateOrEdit(CreateOrEditCategoryGroupSubsystemModelInput input);

    }
}