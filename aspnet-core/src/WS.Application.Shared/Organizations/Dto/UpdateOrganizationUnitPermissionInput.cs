using System.Collections.Generic;
using WS.Dto;

namespace WS.Organizations.Dto
{
    public class UpdateOrganizationUnitPermissionInput
    {
        public long OrganizationUnitId { get; set; }

        public int RoleUnitId { get; set; }

        public List<long> GrantedPermissionIds { get; set; }
    }
}