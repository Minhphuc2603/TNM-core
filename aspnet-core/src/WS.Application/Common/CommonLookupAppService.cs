using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Collections.Extensions;
using Abp.Extensions;
using Abp.Linq.Extensions;
using Abp.Runtime.Session;
using Microsoft.EntityFrameworkCore;
using WS.Common.Dto;
using WS.Editions;
using WS.Editions.Dto;

namespace WS.Common
{
    [AbpAuthorize]
    public class CommonLookupAppService : WSAppServiceBase, ICommonLookupAppService
    {
        private readonly EditionManager _editionManager;

        public CommonLookupAppService(EditionManager editionManager)
        {
            _editionManager = editionManager;
        }

        public async Task<ListResultDto<SubscribableEditionComboboxItemDto>> GetEditionsForCombobox(bool onlyFreeItems = false)
        {
            var subscribableEditions = (await _editionManager.Editions.Cast<SubscribableEdition>().ToListAsync())
                .WhereIf(onlyFreeItems, e => e.IsFree)
                .OrderBy(e => e.MonthlyPrice);

            return new ListResultDto<SubscribableEditionComboboxItemDto>(
                subscribableEditions.Select(e => new SubscribableEditionComboboxItemDto(e.Id.ToString(), e.DisplayName, e.IsFree)).ToList()
            );
        }

        public async Task<PagedResultDto<NameValueDto>> FindUsers(FindUsersInput input)
        {
            if (AbpSession.TenantId != null)
            {
                //Prevent tenants to get other tenant's users.
                input.TenantId = AbpSession.TenantId;
            }

            using (CurrentUnitOfWork.SetTenantId(input.TenantId))
            {
                var query = UserManager.Users
                    .WhereIf(
                        !input.Filter.IsNullOrWhiteSpace(),
                        u =>
                            u.Name.Contains(input.Filter) ||
                            u.Surname.Contains(input.Filter) ||
                            u.UserName.Contains(input.Filter) ||
                            u.EmailAddress.Contains(input.Filter)
                    ).WhereIf(input.ExcludeCurrentUser, u => u.Id != AbpSession.GetUserId());

                var userCount = await query.CountAsync();
                var users = await query
                    .OrderBy(u => u.Name)
                    .ThenBy(u => u.Surname)
                    .PageBy(input)
                    .ToListAsync();

                return new PagedResultDto<NameValueDto>(
                    userCount,
                    users.Select(u =>
                        new NameValueDto(
                            u.FullName + " (" + u.EmailAddress + ")",
                            u.Id.ToString()
                            )
                        ).ToList()
                    );
            }
        }

        public GetDefaultEditionNameOutput GetDefaultEditionName()
        {
            return new GetDefaultEditionNameOutput
            {
                Name = EditionManager.DefaultEditionName
            };
        }

        public List<SubsystemsConsts> GetSubsystemsConsts()
        {
            var list = new List<SubsystemsConsts> () {
                new SubsystemsConsts { Id = 1, Name = "PersonnelManagement" },
                new SubsystemsConsts { Id = 2, Name = "CustomerManagement" },
                new SubsystemsConsts { Id = 3, Name = "SalesManagement" },
                new SubsystemsConsts { Id = 4, Name = "PurchaseManagement" },
                new SubsystemsConsts { Id = 5, Name = "InventoryManagement" },
                new SubsystemsConsts { Id = 6, Name = "ProductionManagement" },
                new SubsystemsConsts { Id = 7, Name = "FinancialManagement" },
                new SubsystemsConsts { Id = 8, Name = "ProjectManagement" },
                new SubsystemsConsts { Id = 9, Name = "GeneralCategory" },
            };

            return list;
        }

        public List<RoleUnitConsts> GetRoleUnitConsts()
        {
            var list = new List<RoleUnitConsts>() {
                new RoleUnitConsts { Id = 1, Name = "Manager"},
                new RoleUnitConsts { Id = 2, Name = "Employee"}
            };

            return list;
        }

        public List<DataPermissonConsts> GetDataPermissonConsts()
        {
            var list = new List<DataPermissonConsts>() {
                new DataPermissonConsts { Id = 1, Code = "Module1", ParentId = 0, Level = 0 },
                new DataPermissonConsts { Id = 2, Code = "Module1_1", ParentId = 1, Level = 1 },
                new DataPermissonConsts { Id = 3, Code = "Module1_2", ParentId = 1, Level = 1 },
                new DataPermissonConsts { Id = 4, Code = "Module2", ParentId = 0, Level = 0 },
                new DataPermissonConsts { Id = 5, Code = "Module2_1", ParentId = 4, Level = 1 },
                new DataPermissonConsts { Id = 6, Code = "Module3", ParentId = 0, Level = 0 },
            };

            return list;
        }
    }
}
