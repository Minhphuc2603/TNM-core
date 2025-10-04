using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using WS.DataPermissons.Dtos;
using WS.Dto;

namespace WS.DataPermissons
{
    public interface IDataPermissonsAppService : IApplicationService
    {
        Task<PagedResultDto<GetDataPermissonForViewDto>> GetAll(GetAllDataPermissonsInput input);

        Task<GetDataPermissonForViewDto> GetDataPermissonForView(long id);

        Task<GetDataPermissonForEditOutput> GetDataPermissonForEdit(EntityDto<long> input);

        Task CreateOrEdit(CreateOrEditDataPermissonDto input);

        Task Delete(EntityDto<long> input);

        Task<PagedResultDto<DataPermissonOrganizationUnitLookupTableDto>> GetAllOrganizationUnitForLookupTable(GetAllForLookupTableInput input);

    }
}