using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Application.Services.Dto;
using Abp.Threading;
using WS.Common.Dto;
using WS.DataPermissons;
using WS.Editions.Dto;

namespace WS.Common
{
    public class ProxyCommonLookupAppService : ProxyAppServiceBase, ICommonLookupAppService
    {
        public async Task<ListResultDto<SubscribableEditionComboboxItemDto>> GetEditionsForCombobox(bool onlyFreeItems = false)
        {
            return await ApiClient.GetAsync<ListResultDto<SubscribableEditionComboboxItemDto>>(GetEndpoint(nameof(GetEditionsForCombobox)));
        }

        public async Task<PagedResultDto<NameValueDto>> FindUsers(FindUsersInput input)
        {
            return await ApiClient.PostAsync<PagedResultDto<NameValueDto>>(GetEndpoint(nameof(FindUsers)), input);
        }

        public GetDefaultEditionNameOutput GetDefaultEditionName()
        {
            return AsyncHelper.RunSync(() =>
                ApiClient.GetAsync<GetDefaultEditionNameOutput>(GetEndpoint(nameof(GetDefaultEditionName))));
        }

        public List<SubsystemsConsts> GetSubsystemsConsts()
        {
            throw new System.NotImplementedException();
        }

        public List<RoleUnitConsts> GetRoleUnitConsts()
        {
            throw new System.NotImplementedException();
        }

        public List<DataPermissonConsts> GetDataPermissonConsts()
        {
            throw new System.NotImplementedException();
        }
    }
}
