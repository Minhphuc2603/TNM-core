using Abp.Runtime.Validation;
using System;
using System.Collections.Generic;
using System.Text;
using WS.Dto;

namespace WS.Authorization.Roles.Dto
{
    public class GetListUserRoleInput: PagedAndSortedInputDto, IShouldNormalize
    {
        public int RoleId { get; set; }
        public string Filter { get; set; }

        public void Normalize()
        {
            Filter = Filter?.Trim();
        }
    }
}
