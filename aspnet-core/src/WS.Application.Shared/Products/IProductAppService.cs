using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using WS.Products.Dtos;
using System.Collections.Generic;
using WS.Dto;

namespace WS.Products
{
    public interface IProductAppService : IApplicationService
    {
        Task<PagedResultDto<ProductDto>> GetAll(GetAllProductsInput input);
        Task<GetProductForEditOutputDto> GetProductForEdit(long id);
        Task CreateOrUpdateProduct(CreateUpdateProductDto input);
        Task DeleteProduct(EntityDto<long> input);
        Task UpdateStatus(List<long> id, int statusValue);
        Task<List<ProductDto>> GetAllForLookupTable(GetAllForLookupTableInputDto input);
    }
}