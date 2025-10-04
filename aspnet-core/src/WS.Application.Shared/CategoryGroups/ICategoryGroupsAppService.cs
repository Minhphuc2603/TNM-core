using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using WS.CategoryGroups.Dtos;
using WS.Dto;
using WS.Subsystems.Dtos;

namespace WS.CategoryGroups
{
    public interface ICategoryGroupsAppService : IApplicationService
    {
        Task<PagedResultDto<GetCategoryGroupForViewDto>> GetAll(GetAllCategoryGroupsInput input);

        Task<GetCategoryGroupForViewDto> GetCategoryGroupForView(long id);

        Task<GetCategoryGroupForEditOutput> GetCategoryGroupForEdit(EntityDto<long> input);

        GetAllSubsystemOutput GetAllSubsystem();

        Task CreateOrEdit(CreateOrEditCategoryGroupDto input);

        Task Delete(EntityDto<long> input);

    }
}