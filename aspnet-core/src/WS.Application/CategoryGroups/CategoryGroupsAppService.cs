using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using WS.CategoryGroups.Dtos;
using WS.Dto;
using Abp.Application.Services.Dto;
using WS.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;
using Abp.UI;
using WS.Storage;
using Abp.Auditing;
using WS.CategoryGroupSubsystems;
using System.Reflection.PortableExecutable;
using Castle.MicroKernel;
using AutoMapper.QueryableExtensions;
using WS.Common;
using WS.Subsystems.Dtos;

namespace WS.CategoryGroups
{
    [AbpAuthorize(AppPermissions.Pages_Settings_CategoryGroups)]
    public class CategoryGroupsAppService : WSAppServiceBase, ICategoryGroupsAppService
    {
        private readonly IRepository<CategoryGroup, long> _categoryGroupRepository;
        private readonly IRepository<CategoryGroupSubsystem, long> _categoryGroupSubsystemRepository;
        private readonly ICommonLookupAppService _commonLookupAppService;

        public CategoryGroupsAppService(IRepository<CategoryGroup, long> categoryGroupRepository, IRepository<CategoryGroupSubsystem, long> categoryGroupSubsystemRepository, ICommonLookupAppService commonLookupAppService)
        {
            _categoryGroupRepository = categoryGroupRepository;
            _categoryGroupSubsystemRepository = categoryGroupSubsystemRepository;
            _commonLookupAppService = commonLookupAppService;
        }

        public virtual async Task<PagedResultDto<GetCategoryGroupForViewDto>> GetAll(GetAllCategoryGroupsInput input)
         {
            var filteredCategoryGroups = _categoryGroupRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Name.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter), e => e.Name.Contains(input.NameFilter));
            var categoryGroup_Subsystem = _categoryGroupSubsystemRepository.GetAll();
            var categoryGroup_SubsystemId = categoryGroup_Subsystem.Select(x => x.CategoryGroupId);

            var pagedAndFilteredCategoryGroups = filteredCategoryGroups
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var categoryGroups = from o in pagedAndFilteredCategoryGroups
                                 /*join subsystem in _categoryGroup_SubsystemRepository.GetAll() on o.Id equals subsystem.CategoryGroupId into joinedItems
                                 from joinedItem in joinedItems.DefaultIfEmpty()*/
                                 select new
                                 {         
                                     o.Name,
                                     Id = o.Id
                                 };


            var totalCount = await filteredCategoryGroups.CountAsync();

            var dbList = await categoryGroups.ToListAsync();
            var results = new List<GetCategoryGroupForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetCategoryGroupForViewDto()
                {
                    CategoryGroup = new CategoryGroupDto
                    {
                        SubsystemCount = categoryGroup_Subsystem.Count(x => x.CategoryGroupId == o.Id),
                        SubsystemId = categoryGroup_Subsystem
                        .Where(x => x.CategoryGroupId == o.Id)
                        .Select(y => y.SubsystemId)
                        .ToList(),
                        Name = o.Name,
                        Id = o.Id, 
                    },
                };

                results.Add(res);
            }

            return new PagedResultDto<GetCategoryGroupForViewDto>(
                totalCount,
                results
            );

        }

        

        public virtual async Task<GetCategoryGroupForViewDto> GetCategoryGroupForView(long id)
        {
            var categoryGroup = await _categoryGroupRepository.GetAsync(id);

            var output = new GetCategoryGroupForViewDto { CategoryGroup = ObjectMapper.Map<CategoryGroupDto>(categoryGroup) };

            return output;
        }

        [AbpAuthorize(AppPermissions.Pages_Settings_CategoryGroups_Edit)]
        public virtual async Task<GetCategoryGroupForEditOutput> GetCategoryGroupForEdit(EntityDto<long> input)
        {
            var categoryGroup = await _categoryGroupRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetCategoryGroupForEditOutput { CategoryGroup = ObjectMapper.Map<CreateOrEditCategoryGroupDto>(categoryGroup) };

            return output;
        }

        public virtual async Task CreateOrEdit(CreateOrEditCategoryGroupDto input)
        {
            if (input.Id == null)
            {
                await Create(input);
            }
            else
            {
                await Update(input);
            }
        }

        [AbpAuthorize(AppPermissions.Pages_Settings_CategoryGroups_Create)]
        protected virtual async Task Create(CreateOrEditCategoryGroupDto input)
        {
            var categoryGroup = ObjectMapper.Map<CategoryGroup>(input);

            if (AbpSession.TenantId != null)
            {
                categoryGroup.TenantId = (int?)AbpSession.TenantId;
            }

            await _categoryGroupRepository.InsertAsync(categoryGroup);

        }

        [AbpAuthorize(AppPermissions.Pages_Settings_CategoryGroups_Edit)]
        protected virtual async Task Update(CreateOrEditCategoryGroupDto input)
        {
            var categoryGroup = await _categoryGroupRepository.FirstOrDefaultAsync((long)input.Id);
            ObjectMapper.Map(input, categoryGroup);

        }

        //[AbpAuthorize(AppPermissions.Pages_Settings_CategoryGroups_Delete)]
        public virtual async Task Delete(EntityDto<long> input)
        {
            await _categoryGroupRepository.DeleteAsync(input.Id);
        }

        public GetAllSubsystemOutput GetAllSubsystem()
        {
            try
            {
                var output = new GetAllSubsystemOutput();
                output.ListSubsystem = _commonLookupAppService.GetSubsystemsConsts();

                return output;
            }
            catch (Exception e)
            {

                throw;
            }
    
        }
    }
}