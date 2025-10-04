using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Authorization.Users;
using Abp.Domain.Repositories;
using Abp.Extensions;
using Abp.Linq.Extensions;
using Abp.Organizations;
using Abp.Zero.Configuration;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using WS.Authorization.Permissions;
using WS.Authorization.Permissions.Dto;
using WS.Authorization.Roles.Dto;
using WS.Authorization.Users;
using WS.Authorization.Users.Dto;

namespace WS.Authorization.Roles
{
    /// <summary>
    /// Application service that is used by 'role management' page.
    /// </summary>
    [AbpAuthorize(AppPermissions.Pages_Settings_Roles)]
    public class RoleAppService : WSAppServiceBase, IRoleAppService
    {
        private readonly RoleManager _roleManager;
        private readonly IRoleManagementConfig _roleManagementConfig;
        private readonly IRepository<UserRole, long> _userRole;
        private readonly IRepository<Role> _roleRepository;
        private readonly IRepository<UserRole, long> _userRoleRepository;
        private readonly IRepository<UserOrganizationUnit, long> _userOrganizationUnitRepository;
        private readonly IRepository<OrganizationUnit, long> _organizationUnitRepository;

        public RoleAppService(
            RoleManager roleManager,
            IRoleManagementConfig roleManagementConfig,
            IRepository<UserRole, long> userRole,
            IRepository<Role> roleRepository,
            IRepository<UserRole, long> userRoleRepository,
            IRepository<UserOrganizationUnit, long> userOrganizationUnitRepository,
            IRepository<OrganizationUnit, long> organizationUnitRepository)
        {
            _roleManager = roleManager;
            _roleManagementConfig = roleManagementConfig;
            _userRole = userRole;
            _roleRepository = roleRepository;
            _userRoleRepository = userRoleRepository;
            _userOrganizationUnitRepository = userOrganizationUnitRepository;
            _organizationUnitRepository = organizationUnitRepository;
        }

        [HttpPost]
        public async Task<ListResultDto<RoleListDto>> GetRoles(GetRolesInput input)
        {
            var query = _roleManager.Roles;

            if (input.Permissions != null && input.Permissions.Any(p => !string.IsNullOrEmpty(p)))
            {
                input.Permissions = input.Permissions.Where(p => !string.IsNullOrEmpty(p)).ToList();

                var staticRoleNames = _roleManagementConfig.StaticRoles.Where(
                    r => r.GrantAllPermissionsByDefault &&
                         r.Side == AbpSession.MultiTenancySide
                ).Select(r => r.RoleName).ToList();

                foreach (var permission in input.Permissions)
                {
                    query = query.Where(r =>
                        r.Permissions.Any(rp => rp.Name == permission)
                            ? r.Permissions.Any(rp => rp.Name == permission && rp.IsGranted)
                            : staticRoleNames.Contains(r.Name)
                    );
                }
            }

            var ur = _userRole.GetAll();

            var roles = await (from r in query
                               let count = ur.Where(x => x.RoleId == r.Id && x.TenantId == AbpSession.TenantId).Count()
                               select new RoleListDto
                               {
                                   Id = r.Id,
                                   Name = r.Name,
                                   DisplayName = r.DisplayName,
                                   IsStatic = r.IsStatic,
                                   IsDefault = r.IsDefault,
                                   CreationTime = r.CreationTime,
                                   Description = r.Description,
                                   CountUsage = count
                               }).ToListAsync();


            return new ListResultDto<RoleListDto>(ObjectMapper.Map<List<RoleListDto>>(roles));
        }


        [AbpAuthorize(AppPermissions.Pages_Settings_Roles_Create, AppPermissions.Pages_Settings_Roles_Edit)]
        public async Task<GetRoleForEditOutput> GetRoleForEdit(NullableIdDto input)
        {
            var permissions = PermissionManager.GetAllPermissions();
            var grantedPermissions = new Permission[0];
            RoleEditDto roleEditDto;

            if (input.Id.HasValue) //Editing existing role?
            {
                var role = await _roleManager.GetRoleByIdAsync(input.Id.Value);
                grantedPermissions = (await _roleManager.GetGrantedPermissionsAsync(role)).ToArray();
                roleEditDto = ObjectMapper.Map<RoleEditDto>(role);
            }
            else
            {
                roleEditDto = new RoleEditDto();
            }

            return new GetRoleForEditOutput
            {
                Role = roleEditDto,
                Permissions = ObjectMapper.Map<List<FlatPermissionDto>>(permissions).OrderBy(p => p.DisplayName).ToList(),
                GrantedPermissionNames = grantedPermissions.Select(p => p.Name).ToList()
            };
        }

        public async Task CreateOrUpdateRole(CreateOrUpdateRoleInput input)
        {
            if (input.Role.Id.HasValue)
            {
                await UpdateRoleAsync(input);
            }
            else
            {
                await CreateRoleAsync(input);
            }
        }

        [AbpAuthorize(AppPermissions.Pages_Settings_Roles_Delete)]
        public async Task DeleteRole(EntityDto input)
        {
            var role = await _roleManager.GetRoleByIdAsync(input.Id);

            var users = await UserManager.GetUsersInRoleAsync(role.Name);
            foreach (var user in users)
            {
                CheckErrors(await UserManager.RemoveFromRoleAsync(user, role.Name));
            }

            CheckErrors(await _roleManager.DeleteAsync(role));
        }

        //[AbpAuthorize(AppPermissions.Pages_Settings_Roles_Edit)]
        protected virtual async Task UpdateRoleAsync(CreateOrUpdateRoleInput input)
        {
            Debug.Assert(input.Role.Id != null, "input.Role.Id should be set.");

            var role = await _roleManager.GetRoleByIdAsync(input.Role.Id.Value);
            role.DisplayName = input.Role.DisplayName;
            role.IsDefault = input.Role.IsDefault;
            role.Description = input.Role.Description;

            await UpdateGrantedPermissionsAsync(role, input.GrantedPermissionNames);
        }

        //[AbpAuthorize(AppPermissions.Pages_Settings_Roles_Create)]
        protected virtual async Task CreateRoleAsync(CreateOrUpdateRoleInput input)
        {
            var role = new Role(AbpSession.TenantId, input.Role.DisplayName) { IsDefault = input.Role.IsDefault, Description = input.Role.Description };
            CheckErrors(await _roleManager.CreateAsync(role));
            await CurrentUnitOfWork.SaveChangesAsync(); //It's done to get Id of the role.
            await UpdateGrantedPermissionsAsync(role, input.GrantedPermissionNames);
        }

        private async Task UpdateGrantedPermissionsAsync(Role role, List<string> grantedPermissionNames)
        {
            var grantedPermissions = PermissionManager.GetPermissionsFromNamesByValidating(grantedPermissionNames);
            await _roleManager.SetGrantedPermissionsAsync(role, grantedPermissions);
        }

        public async Task<GetListUserRoleOutput> GetListUserRole(GetListUserRoleInput input)
        {
            var role = await _roleRepository.GetAsync(input.RoleId);
            var users = (from user in UserManager.Users
                               join ur in _userRole.GetAll() on user.Id equals ur.UserId
                               join uo in _userOrganizationUnitRepository.GetAll() on user.Id equals uo.UserId into uorJoined
                               from uo in uorJoined.DefaultIfEmpty()
                               join or in _organizationUnitRepository.GetAll() on uo.OrganizationUnitId equals or.Id into orrJoined
                               from or in orrJoined.DefaultIfEmpty()
                               where ur.RoleId == input.RoleId
                               select new UserListDto
                               {
                                   Id = user.Id,
                                   UserName= user.UserName,
                                   Name = user.Name,
                                   Surname = user.Surname,
                                   UnitName = (or != null) ? or.DisplayName : null
                               })
                               .WhereIf(
                                    !input.Filter.IsNullOrWhiteSpace(),
                                    u =>
                                        u.Name.Contains(input.Filter) ||
                                        u.Surname.Contains(input.Filter) ||
                                        u.UserName.Contains(input.Filter) ||
                                        u.UnitName.Contains(input.Filter)
                               );

            var totalCount = await users.CountAsync();

            var dataResult = await users.PageBy(input).ToListAsync();

            return new GetListUserRoleOutput
            {
                ListUser = new PagedResultDto<UserListDto>(
                    totalCount,
                    ObjectMapper.Map<List<UserListDto>>(users)
                ),
                RoleName = role.DisplayName
            };
        }
    }
}
