using Castle.MicroKernel.Registration;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WS.EntityFrameworkCore;

namespace WS.Migrations.Seed.Tenants
{
    public class TenantCategoryGroups
    {
        private readonly WSDbContext _context;
        private readonly List<int> _tenantIdList;

        public TenantCategoryGroups(WSDbContext context)
        {
            _context = context;
            _tenantIdList = _context.Tenants.IgnoreQueryFilters().Select(x => x.Id).ToList();
        }

        public void Create()
        {
            CreateCategoryGroups();
        }

        private void CreateCategoryGroups()
        {
            var listCategoryGroup = new List<CategoryGroups.CategoryGroup>()
                {
                    new CategoryGroups.CategoryGroup { Code = "CREDENTIAL", Name = "Bằng cấp"},
                    new CategoryGroups.CategoryGroup { Code = "POSITION", Name = "Chức vụ"},
                    new CategoryGroups.CategoryGroup { Code = "GENDER", Name = "Giới tính"},
                    new CategoryGroups.CategoryGroup { Code = "UNIT", Name = "Đơn vị tính"},
                    new CategoryGroups.CategoryGroup { Code = "CURRENCY_UNIT", Name = "Đơn vị tiền"},
                };

            _tenantIdList.ForEach(item =>
            {
                var _tenantId = item;
                listCategoryGroup.ForEach(categoryGroup =>
                {
                    var categoryGroups = _context.CategoryGroups.IgnoreQueryFilters()
                        .FirstOrDefault(r => r.TenantId == _tenantId && r.Code == categoryGroup.Code);

                    if (categoryGroups == null)
                    {
                        categoryGroups = _context.CategoryGroups
                            .Add(new CategoryGroups.CategoryGroup { Name = categoryGroup.Name, Code = categoryGroup.Code, TenantId = _tenantId }).Entity;
                    }
                });

               _context.SaveChanges();
            });
        }
    }
}
