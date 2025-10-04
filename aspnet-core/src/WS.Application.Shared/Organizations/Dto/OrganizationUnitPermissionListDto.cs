using System.Collections.Generic;
using WS.Common;

namespace WS.Organizations.Dto
{
    public class OrganizationUnitPermissionListDto
    {
        public List<RoleUnitConsts> RoleUnits { get; set; }

        public List<DataPermissonConsts> Permissions { get; set; }

        public List<long> GrantedPermissionRoleManagerIds { get; set; }

        public List<long> GrantedPermissionRoleEmployeeIds { get; set; }
    }
}