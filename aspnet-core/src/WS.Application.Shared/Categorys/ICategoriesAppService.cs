using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using WS.Categorys.Dtos;
using WS.Dto;
using System.Collections.Generic;
using WS.CategoryGroups.Dtos;

namespace WS.Categorys
{
    public interface ICategoriesAppService : IApplicationService
    {
        Task<PagedResultDto<CategoryDto>> GetAll(GetAllCategoriesInput input);

        Task<List<CategoryGroupDto>> GetAllCategoryGroup(long id);

        Task<GetCategoryForViewDto> GetCategoryForView(long id);

        Task<GetCategoryForEditOutput> GetCategoryForEdit(EntityDto<long> input);

        Task CreateOrEdit(CreateOrEditCategoryDto input);

        Task UpdateStatus(List<long> id, int statusValue);

        Task UpdateType(CreateOrEditCategoryDto input);

        Task Delete(EntityDto<long> input);

    }
}