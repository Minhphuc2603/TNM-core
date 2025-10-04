using WS.CategoryGroups;
using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using WS.Categorys.Exporting;
using WS.Categorys.Dtos;
using WS.Dto;
using Abp.Application.Services.Dto;
using WS.Authorization;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;
using WS.Common;
using WS.CategoryGroups.Dtos;
using Microsoft.AspNetCore.Http;
using WS.CategoryGroupSubsystems;
using PayPalCheckoutSdk.Orders;
using System.Reflection.PortableExecutable;
using NPOI.SS.Formula.Functions;

namespace WS.Categorys
{
    [AbpAuthorize(AppPermissions.Pages_Settings_CategoryGroups)]
    public class CategoriesAppService : WSAppServiceBase, ICategoriesAppService
    {
        private readonly IRepository<Category, long> _categoryRepository;
        private readonly IRepository<CategoryGroup, long> _categoryGroupRepository;
        private readonly IRepository<CategoryGroupSubsystem, long> _categoryGroupSubsystemRepository;



        public CategoriesAppService(IRepository<CategoryGroupSubsystem, long> categoryGroupSubsystemRepository, IRepository<Category, long> categoryRepository, IRepository<CategoryGroup, long> categoryGroupRepository)
        {
            _categoryRepository = categoryRepository;
            _categoryGroupRepository = categoryGroupRepository;
            _categoryGroupSubsystemRepository = categoryGroupSubsystemRepository;
        }

        public virtual async Task<PagedResultDto<CategoryDto>> GetAll(GetAllCategoriesInput input)
        {

            var filteredCategories = _categoryRepository.GetAll()
                        .Include(e => e.CategoryGroupFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Name.Contains(input.Filter) || e.Code.Contains(input.Filter) || e.Description.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter), e => e.Name.Contains(input.NameFilter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.CodeFilter), e => e.Code.Contains(input.CodeFilter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description.Contains(input.DescriptionFilter))
                        .WhereIf(input.MinStatusFilter != null, e => e.Status >= input.MinStatusFilter)
                        .WhereIf(input.MaxStatusFilter != null, e => e.Status <= input.MaxStatusFilter)
                        .WhereIf(input.MinTypeFilter != null, e => e.Type >= input.MinTypeFilter)
                        .WhereIf(input.MaxTypeFilter != null, e => e.Type <= input.MaxTypeFilter)
                        .WhereIf(input.MinOrderFilter != null, e => e.Order >= input.MinOrderFilter)
                        .WhereIf(input.MaxOrderFilter != null, e => e.Order <= input.MaxOrderFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.CategoryGroupNameFilter), e => e.CategoryGroupFk != null && e.CategoryGroupFk.Name == input.CategoryGroupNameFilter)
                        .Where(e => e.CategoryGroupId == input.CategoryGroupId);

            var pagedAndFilteredCategories = filteredCategories
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var results = await (from o in pagedAndFilteredCategories
                             join o1 in _categoryGroupRepository.GetAll() on o.CategoryGroupId equals o1.Id into j1
                             from s1 in j1.DefaultIfEmpty()

                             select new CategoryDto
                             {
                                 Id = o.Id,
                                 Name = o.Name,
                                 Code = o.Code,
                                 Description = o.Description,
                                 Status = o.Status,
                                 Type = o.Type,
                                 Order = o.Order,
                                 CategoryGroupId = o.CategoryGroupId,
                                 TypeBoolean = o.Type == 1 ? true : false,
                                 AllowDelete = o.AllowDelete,
                                 AllowEdit = o.AllowEdit,
                             })
                             .OrderBy(x => x.Order)
                             .ToListAsync();

            var totalCount = await filteredCategories.CountAsync();

            return new PagedResultDto<CategoryDto>(
                totalCount,
                results
            );

        }

        public virtual async Task<List<CategoryGroupDto>> GetAllCategoryGroup(long id)
        {
            var results = new List<CategoryGroupDto>();

            //Nếu chọn tất cả phân hệ
            if (id == 100)
            {
                results = await (from s in _categoryGroupSubsystemRepository.GetAll()
                                 join cg in _categoryGroupRepository.GetAll() on s.CategoryGroupId equals cg.Id into j1
                                 from s1 in j1.DefaultIfEmpty()
                                 select new CategoryGroupDto
                                 { 
                                     Id = s1.Id,
                                     Name = s1.Name,
                                     Code = s1.Code,
                                     SubsystemId = s1.CategoryGroupSubsystems.Select(x => x.SubsystemId).ToList()
                                 })
                                 .GroupBy(dto => dto.Code) // Nhóm các bản ghi theo trường Name
                                 .Select(group => group.First()) // Chọn bản ghi đầu tiên trong mỗi nhóm (lọc theo trường Name trùng nhau)
                                 .ToListAsync();


                //results = await (from cg in _categoryGroupRepository.GetAll()
                //                 select new CategoryGroupDto
                //                 {
                //                     Id = cg.Id,
                //                     Name = cg.Name,
                //                     SubsystemId = cg.CategoryGroup_Subsystems.Select(x => x.SubsystemId).ToList()
                //                 }).ToListAsync();

            }
            //Nếu chọn 1 phân hệ cụ thể
            else
            {
                results = await (from s in _categoryGroupSubsystemRepository.GetAll()
                                 join cg in _categoryGroupRepository.GetAll() on s.CategoryGroupId equals cg.Id into j1
                                 from s1 in j1.DefaultIfEmpty()
                                 where s.SubsystemId == id
                                 select new CategoryGroupDto
                                 {
                                    Id = s1.Id,
                                    Name = s1.Name,
                                    SubsystemId = s1.CategoryGroupSubsystems.Select(x => x.SubsystemId).ToList()
                                 }).ToListAsync();
            }

            return results;
        }

        public virtual async Task<GetCategoryForViewDto> GetCategoryForView(long id)
        {
            var category = await _categoryRepository.GetAsync(id);

            var output = new GetCategoryForViewDto { Category = ObjectMapper.Map<CategoryDto>(category) };

            if (output.Category.CategoryGroupId != null)
            {
                var _lookupCategoryGroup = await _categoryGroupRepository.FirstOrDefaultAsync((long)output.Category.CategoryGroupId);
                output.CategoryGroupName = _lookupCategoryGroup?.Name?.ToString();
            }

            return output;
        }

        [AbpAuthorize(AppPermissions.Pages_Settings_CategoryGroups_Edit)]
        public virtual async Task<GetCategoryForEditOutput> GetCategoryForEdit(EntityDto<long> input)
        {
            var category = await _categoryRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetCategoryForEditOutput { Category = ObjectMapper.Map<CreateOrEditCategoryDto>(category) };

            if (output.Category.CategoryGroupId != null)
            {
                var _lookupCategoryGroup = await _categoryGroupRepository.FirstOrDefaultAsync((long)output.Category.CategoryGroupId);
                output.CategoryGroupName = _lookupCategoryGroup?.Name?.ToString();
            }

            return output;
        }

        public virtual async Task CreateOrEdit(CreateOrEditCategoryDto input)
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

        public virtual async Task UpdateStatus(List<long> id, int statusValue)
        {
            var listCategory = _categoryRepository.GetAll().Where(e => id.Contains(e.Id)).ToList();
            foreach (var category in listCategory)
            {
                category.Status = statusValue;
                await _categoryRepository.UpdateAsync(category);
            }
        }

        [AbpAuthorize(AppPermissions.Pages_Settings_CategoryGroups_Create)]
        protected virtual async Task Create(CreateOrEditCategoryDto input)
        {
            var category = ObjectMapper.Map<Category>(input);

            if (AbpSession.TenantId != null)
            {
                category.TenantId = (int?)AbpSession.TenantId;
            }

            await _categoryRepository.InsertAsync(category);
        }

        [AbpAuthorize(AppPermissions.Pages_Settings_CategoryGroups_Edit)]
        protected virtual async Task Update(CreateOrEditCategoryDto input)
        {
            var category = await _categoryRepository.FirstOrDefaultAsync((long)input.Id);
            ObjectMapper.Map(input, category);
        }

        [AbpAuthorize(AppPermissions.Pages_Settings_CategoryGroups_Edit)]
        public virtual async Task UpdateType(CreateOrEditCategoryDto input)
        {
            var categories = await _categoryRepository.GetAll().Where(x => x.CategoryGroupId == input.CategoryGroupId).ToListAsync();
            foreach (var item in categories)
            {
                item.Type = 2;
                if (item.Id == input.Id) item.Type = 1;
                await _categoryRepository.UpdateAsync(item);
            }
        }

        [AbpAuthorize(AppPermissions.Pages_Settings_CategoryGroups_Delete)]
        public virtual async Task Delete(EntityDto<long> input)
        {
            await _categoryRepository.DeleteAsync(input.Id);
        }

        [AbpAuthorize(AppPermissions.Pages_Settings_CategoryGroups)]
        public async Task<List<CategoryCategoryGroupLookupTableDto>> GetAllCategoryGroupForTableDropdown()
        {
            return await _categoryGroupRepository.GetAll()
                .Select(categoryGroup => new CategoryCategoryGroupLookupTableDto
                {
                    Id = categoryGroup.Id,
                    DisplayName = categoryGroup == null || categoryGroup.Name == null ? "" : categoryGroup.Name.ToString()
                }).ToListAsync();
        }

    }
}