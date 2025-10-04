using Abp.Organizations;

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using WS.DataPermissons.Dtos;
using WS.Dto;
using Abp.Application.Services.Dto;
using WS.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;
using Abp.UI;
using WS.Storage;

namespace WS.DataPermissons
{
    public class DataPermissonsAppService : WSAppServiceBase, IDataPermissonsAppService
    {
        private readonly IRepository<DataPermisson, long> _dataPermissonRepository;
        private readonly IRepository<OrganizationUnit, long> _lookup_organizationUnitRepository;

        public DataPermissonsAppService(IRepository<DataPermisson, long> dataPermissonRepository, IRepository<OrganizationUnit, long> lookup_organizationUnitRepository)
        {
            _dataPermissonRepository = dataPermissonRepository;
            _lookup_organizationUnitRepository = lookup_organizationUnitRepository;

        }

        public virtual async Task<PagedResultDto<GetDataPermissonForViewDto>> GetAll(GetAllDataPermissonsInput input)
        {

            var filteredDataPermissons = _dataPermissonRepository.GetAll()
                        .Include(e => e.OrganizationUnitFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.OrganizationUnitDisplayNameFilter), e => e.OrganizationUnitFk != null && e.OrganizationUnitFk.DisplayName == input.OrganizationUnitDisplayNameFilter);

            var pagedAndFilteredDataPermissons = filteredDataPermissons
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var dataPermissons = from o in pagedAndFilteredDataPermissons
                                 join o1 in _lookup_organizationUnitRepository.GetAll() on o.OrganizationUnitId equals o1.Id into j1
                                 from s1 in j1.DefaultIfEmpty()

                                 select new
                                 {

                                     Id = o.Id,
                                     OrganizationUnitDisplayName = s1 == null || s1.DisplayName == null ? "" : s1.DisplayName.ToString()
                                 };

            var totalCount = await filteredDataPermissons.CountAsync();

            var dbList = await dataPermissons.ToListAsync();
            var results = new List<GetDataPermissonForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetDataPermissonForViewDto()
                {
                    DataPermisson = new DataPermissonDto
                    {

                        Id = o.Id,
                    },
                    OrganizationUnitDisplayName = o.OrganizationUnitDisplayName
                };

                results.Add(res);
            }

            return new PagedResultDto<GetDataPermissonForViewDto>(
                totalCount,
                results
            );

        }

        public virtual async Task<GetDataPermissonForViewDto> GetDataPermissonForView(long id)
        {
            var dataPermisson = await _dataPermissonRepository.GetAsync(id);

            var output = new GetDataPermissonForViewDto { DataPermisson = ObjectMapper.Map<DataPermissonDto>(dataPermisson) };

            if (output.DataPermisson.OrganizationUnitId != null)
            {
                var _lookupOrganizationUnit = await _lookup_organizationUnitRepository.FirstOrDefaultAsync((long)output.DataPermisson.OrganizationUnitId);
                output.OrganizationUnitDisplayName = _lookupOrganizationUnit?.DisplayName?.ToString();
            }

            return output;
        }

        public virtual async Task<GetDataPermissonForEditOutput> GetDataPermissonForEdit(EntityDto<long> input)
        {
            var dataPermisson = await _dataPermissonRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetDataPermissonForEditOutput { DataPermisson = ObjectMapper.Map<CreateOrEditDataPermissonDto>(dataPermisson) };

            if (output.DataPermisson.OrganizationUnitId != null)
            {
                var _lookupOrganizationUnit = await _lookup_organizationUnitRepository.FirstOrDefaultAsync((long)output.DataPermisson.OrganizationUnitId);
                output.OrganizationUnitDisplayName = _lookupOrganizationUnit?.DisplayName?.ToString();
            }

            return output;
        }

        public virtual async Task CreateOrEdit(CreateOrEditDataPermissonDto input)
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

        protected virtual async Task Create(CreateOrEditDataPermissonDto input)
        {
            var dataPermisson = ObjectMapper.Map<DataPermisson>(input);

            await _dataPermissonRepository.InsertAsync(dataPermisson);

        }

        protected virtual async Task Update(CreateOrEditDataPermissonDto input)
        {
            var dataPermisson = await _dataPermissonRepository.FirstOrDefaultAsync((long)input.Id);
            ObjectMapper.Map(input, dataPermisson);

        }

        public virtual async Task Delete(EntityDto<long> input)
        {
            await _dataPermissonRepository.DeleteAsync(input.Id);
        }

        public async Task<PagedResultDto<DataPermissonOrganizationUnitLookupTableDto>> GetAllOrganizationUnitForLookupTable(GetAllForLookupTableInput input)
        {
            var query = _lookup_organizationUnitRepository.GetAll().WhereIf(
                   !string.IsNullOrWhiteSpace(input.Filter),
                  e => e.DisplayName != null && e.DisplayName.Contains(input.Filter)
               );

            var totalCount = await query.CountAsync();

            var organizationUnitList = await query
                .PageBy(input)
                .ToListAsync();

            var lookupTableDtoList = new List<DataPermissonOrganizationUnitLookupTableDto>();
            foreach (var organizationUnit in organizationUnitList)
            {
                lookupTableDtoList.Add(new DataPermissonOrganizationUnitLookupTableDto
                {
                    Id = organizationUnit.Id,
                    DisplayName = organizationUnit.DisplayName?.ToString()
                });
            }

            return new PagedResultDto<DataPermissonOrganizationUnitLookupTableDto>(
                totalCount,
                lookupTableDtoList
            );
        }

    }
}