using WS.CategoryGroups;

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using WS.CategoryGroupSubsystems.Dtos;
using WS.Dto;
using Abp.Application.Services.Dto;
using WS.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;
using Abp.UI;
using WS.Storage;
using Stripe.Infrastructure;
using PayPalCheckoutSdk.Orders;
using Microsoft.Azure.KeyVault.Models;

namespace WS.CategoryGroupSubsystems
{
    public class CategoryGroup_SubsystemsAppService : WSAppServiceBase, ICategoryGroupSubsystemsAppService
    {
        private readonly IRepository<CategoryGroupSubsystem, long> _categoryGroup_SubsystemRepository;
        private readonly IRepository<CategoryGroup, long> _categoryGroupRepository;

        public CategoryGroup_SubsystemsAppService(IRepository<CategoryGroupSubsystem, long> categoryGroupSubsystemRepository, IRepository<CategoryGroup, long> categoryGroupRepository)
        {
            _categoryGroup_SubsystemRepository = categoryGroupSubsystemRepository;
            _categoryGroupRepository = categoryGroupRepository;

        }

        public virtual async Task<PagedResultDto<GetCategoryGroupSubsystemForViewDto>> GetAll(GetAllCategoryGroupSubsystemsInput input)
        {

            var filteredCategoryGroup_Subsystems = _categoryGroup_SubsystemRepository.GetAll()
                        .Include(e => e.CategoryGroupFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false)
                        .WhereIf(input.MinSubsystemIdFilter != null, e => e.SubsystemId >= input.MinSubsystemIdFilter)
                        .WhereIf(input.MaxSubsystemIdFilter != null, e => e.SubsystemId <= input.MaxSubsystemIdFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.CategoryGroupNameFilter), e => e.CategoryGroupFk != null && e.CategoryGroupFk.Name == input.CategoryGroupNameFilter);

            var pagedAndFilteredCategoryGroup_Subsystems = filteredCategoryGroup_Subsystems
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var categoryGroup_Subsystems = from o in pagedAndFilteredCategoryGroup_Subsystems
                                           join o1 in _categoryGroupRepository.GetAll() on o.CategoryGroupId equals o1.Id into j1
                                           from s1 in j1.DefaultIfEmpty()

                                           select new
                                           {

                                               o.SubsystemId,
                                               Id = o.Id,
                                               CategoryGroupName = s1 == null || s1.Name == null ? "" : s1.Name.ToString()
                                           };

            var totalCount = await filteredCategoryGroup_Subsystems.CountAsync();

            var dbList = await categoryGroup_Subsystems.ToListAsync();
            var results = new List<GetCategoryGroupSubsystemForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetCategoryGroupSubsystemForViewDto()
                {
                    CategoryGroupSubsystem = new CategoryGroupSubsystemDto
                    {

                        SubsystemId = o.SubsystemId,
                        Id = o.Id,
                    },
                    CategoryGroupName = o.CategoryGroupName
                };

                results.Add(res);
            }

            return new PagedResultDto<GetCategoryGroupSubsystemForViewDto>(
                totalCount,
                results
            );

        }

        public virtual async Task<GetCategoryGroupSubsystemForEditOutput> GetCategoryGroup_SubsystemForEdit(EntityDto<long> input)
        {
            var categoryGroup_Subsystem = await _categoryGroup_SubsystemRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetCategoryGroupSubsystemForEditOutput { CategoryGroupSubsystem = ObjectMapper.Map<CreateOrEditCategoryGroupSubsystemDto>(categoryGroup_Subsystem) };

            if (output.CategoryGroupSubsystem.CategoryGroupId != null)
            {
                var _lookupCategoryGroup = await _categoryGroupRepository.FirstOrDefaultAsync((long)output.CategoryGroupSubsystem.CategoryGroupId);
                output.CategoryGroupName = _lookupCategoryGroup?.Name?.ToString();
            }

            return output;
        }

        public virtual async Task CreateOrEdit(CreateOrEditCategoryGroupSubsystemModelInput input)
        {
            var categoryGroup_Subsystem = _categoryGroup_SubsystemRepository
                    .FirstOrDefault(x => x.SubsystemId == input.SubsystemId && x.CategoryGroupId == input.CreateOrEditCategoryGroupSubsystemModelDto.CategoryGroupId);

            //Nếu tick hoạt động thì categoryGroup_Subsystem == null
            if (categoryGroup_Subsystem == null)
            {   
                var newItem = ObjectMapper.Map<CategoryGroupSubsystem>(input.CreateOrEditCategoryGroupSubsystemModelDto);

                if (AbpSession.TenantId != null)
                {
                    newItem.TenantId = (int?)AbpSession.TenantId;
                }
                await _categoryGroup_SubsystemRepository.InsertAsync(newItem);
            }
            //Nếu untick hoạt động thì categoryGroup_Subsystem != null
            else
            {
                await _categoryGroup_SubsystemRepository.DeleteAsync(categoryGroup_Subsystem.Id);
            }
        }

        protected virtual async Task Create(CreateOrEditCategoryGroupSubsystemDto input)
        {
            var categoryGroup_Subsystem = ObjectMapper.Map<CategoryGroupSubsystem>(input);

            if (AbpSession.TenantId != null)
            {
                categoryGroup_Subsystem.TenantId = (int?)AbpSession.TenantId;
            }

            await _categoryGroup_SubsystemRepository.InsertAsync(categoryGroup_Subsystem);

        }

        protected virtual async Task Update(CreateOrEditCategoryGroupSubsystemDto input)
        {
            /*var categoryGroup_Subsystem = await _categoryGroup_SubsystemRepository.FirstOrDefaultAsync((long)input.Id);
            ObjectMapper.Map(input, categoryGroup_Subsystem);*/

        }

        public virtual async Task Delete(EntityDto<long> input)
        {
            await _categoryGroup_SubsystemRepository.DeleteAsync(input.Id);
        }

    }
}