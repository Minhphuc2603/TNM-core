using Abp.Application.Services.Dto;
using System;
using System.Collections.Generic;
using System.Text;
using WS.Authorization.Users.Dto;

namespace WS.Authorization.Roles.Dto
{
    public class GetListUserRoleOutput
    {
        public PagedResultDto<UserListDto> ListUser { get; set; }
        public string RoleName { get; set; }
    }
}
