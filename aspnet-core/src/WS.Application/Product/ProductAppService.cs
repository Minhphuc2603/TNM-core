using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.Linq.Extensions;
using Abp.UI;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WS.Authorization;
using WS.Categorys;
using WS.Products;
using WS.Products.Dtos;
using System.Linq.Dynamic.Core;






namespace WS.Products
{
    [AbpAuthorize(AppPermissions.Pages_Settings_CategoryGroups)]
    public class ProductAppService : WSAppServiceBase, IProductAppService
    {
        private readonly IRepository<Product, long> _productRepository;
        private readonly IRepository<Category, long> _categoryRepository;

        public ProductAppService(IRepository<Product, long> productRepository, IRepository<Category, long> categoryRepository)
        {
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
        }
        public virtual async Task<PagedResultDto<ProductDto>> GetAll(GetAllProductsInput input)
        {
            var query = _productRepository.GetAll()
                .Include(p => p.CategoryFk)

                .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e =>
                    e.Name.Contains(input.Filter) || e.Code.Contains(input.Filter) || e.Description.Contains(input.Filter))

                .WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter), e => e.Name.Contains(input.NameFilter))

                .WhereIf(!string.IsNullOrWhiteSpace(input.CodeFilter), e => e.Code.Contains(input.CodeFilter))

                .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description.Contains(input.DescriptionFilter))
                .WhereIf(input.MinPriceFilter != null, e => e.Price >= input.MinPriceFilter)
                .WhereIf(input.MaxPriceFilter != null, e => e.Price <= input.MaxPriceFilter)
                .WhereIf(input.MinStockFilter != null, e => e.Stock >= input.MinStockFilter)
                .WhereIf(input.MaxStockFilter != null, e => e.Stock <= input.MaxStockFilter)
                .WhereIf(input.MinStatusFilter != null, e => e.Status >= input.MinStatusFilter)
                .WhereIf(input.MaxStatusFilter != null, e => e.Status <= input.MaxStatusFilter)
                .WhereIf(!string.IsNullOrWhiteSpace(input.CategoryNameFilter), e => e.CategoryFk != null && e.CategoryFk.Name == input.CategoryNameFilter)
                .WhereIf(input.CategoryId.HasValue, e => e.CategoryId == input.CategoryId)
                .WhereIf(!string.IsNullOrWhiteSpace(input.UnitFilter), e => e.Unit.Contains(input.UnitFilter));

            var paged = query
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var results = await (from o in paged
                                 select new ProductDto
                                 {
                                     Id = o.Id,
                                     Name = o.Name,
                                     Code = o.Code,
                                     Description = o.Description,
                                     Price = o.Price,
                                     Stock = o.Stock,
                                     Status = o.Status,
                                     CategoryId = o.CategoryId,
                                     CategoryName = o.CategoryFk != null ? o.CategoryFk.Name : null,
                                     ImageUrl = o.ImageUrl,
                                     CostPrice = o.CostPrice,
                                     Unit = o.Unit,
                                     CreationTime = o.CreationTime,
                                     StatusText = o.Status == 1 ? "Hoạt động" : "Không hoạt động"
                                 }).ToListAsync();

            var totalCount = await query.CountAsync();

            return new PagedResultDto<ProductDto>(totalCount, results);
        }
        public virtual async Task<GetProductForEditOutputDto> GetProductForEdit(long id)
        {
            var product = await _productRepository.FirstOrDefaultAsync(id);
            if (product == null)
                throw new UserFriendlyException(L("ProductNotFound"));

            var output = new GetProductForEditOutputDto
            {
                Product = ObjectMapper.Map<CreateUpdateProductDto>(product)
            };

            if (output.Product.CategoryId != 0)
            {
                var category = await _categoryRepository.FirstOrDefaultAsync(output.Product.CategoryId);
                output.CategoryName = category?.Name;
            }

            return output;
        }
        public virtual async Task CreateOrUpdateProduct(CreateUpdateProductDto input)
        {
            if (input.Id == null)
            {
                await CreateInternal(input);
                
            }
            else
            {
                await UpdateInternal(input);
            }
        }

        //  [AbpAuthorize(AppPermissions.Pages_Settings_CategoryGroups_Create)]
        private async Task CreateInternal(CreateUpdateProductDto input)
        {
            var categoryExists = await _categoryRepository.GetAll().AnyAsync(x => x.Id == input.CategoryId);
            if (!categoryExists)
                throw new UserFriendlyException("Danh mục không tồn tại.");

            if (input.Price < 0)
                throw new UserFriendlyException("Giá phải >= 0.");
            if (input.Stock < 0)
                throw new UserFriendlyException("Tồn kho phải >= 0.");

            var product = ObjectMapper.Map<Product>(input);
            //   if (AbpSession.TenantId != null)
            // {
            //     product.TenantId = (int?)AbpSession.TenantId;
            // }
            await _productRepository.InsertAsync(product);
            

        }
        private async Task UpdateInternal(CreateUpdateProductDto input)
        {

            var product = await _productRepository.FirstOrDefaultAsync((long)input.Id);
            if (product == null)
                throw new UserFriendlyException("Sản phẩm không tồn tại.");


            input.Name = input.Name?.Trim();
            input.Code = input.Code?.Trim().ToUpperInvariant();


            if (input.Price < 0)
                throw new UserFriendlyException("Giá phải >= 0.");
            if (input.Stock < 0)
                throw new UserFriendlyException("Tồn kho phải >= 0.");

            var categoryExists = await _categoryRepository.GetAll().AnyAsync(x => x.Id == input.CategoryId);
            if (!categoryExists)
                throw new UserFriendlyException("Danh mục không tồn tại.");

            var codeExists = await _productRepository.GetAll().AnyAsync(x => x.Code == input.Code && x.Id != input.Id);
            if (codeExists)
                throw new UserFriendlyException("Mã sản phẩm đã tồn tại.");


            ObjectMapper.Map(input, product);
            await _productRepository.UpdateAsync(product);
        }
        public virtual async Task DeleteProduct(EntityDto<long> input)
        {
            var product = await _productRepository.FirstOrDefaultAsync(input.Id);
            if (product == null)
                throw new UserFriendlyException(L("ProductNotFound"));

            // Nếu có rule không cho xóa:
            if (product.AllowDelete == false)
                throw new UserFriendlyException(L("ProductDeleteNotAllowed"));

            await _productRepository.DeleteAsync(input.Id);
        }

        public virtual async Task<List<ProductDto>> GetAllForLookupTable(GetAllForLookupTableInputDto input)
        {
            var filteredProducts = _productRepository.GetAll()
            .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), p => p.Name.Contains(input.Filter))
            .WhereIf(input.CategoryId.HasValue, p => p.CategoryId == input.CategoryId);
            var results = await (from p in filteredProducts
                               select new ProductDto
                               {
                                   Id = p.Id,
                                   Name = p.Name
                               }).ToListAsync();

            return results;
        }

        public virtual async Task UpdateStatus(List<long> id, int statusValue)
        {
            var list = await _productRepository.GetAll().Where(e => id.Contains(e.Id)).ToListAsync();
            foreach (var item in list)
            {
                item.Status = statusValue;
            }
        }
        


    }
}
