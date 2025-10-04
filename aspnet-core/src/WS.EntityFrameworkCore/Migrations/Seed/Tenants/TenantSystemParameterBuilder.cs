using Abp.Configuration;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WS.SystemParameters;
using WS.EntityFrameworkCore;

namespace WS.Migrations.Seed.Tenants
{
    public class TenantSystemParameterBuilder
    {
        private readonly WSDbContext _context;
        private readonly List<int> _tenantIdList;

        public TenantSystemParameterBuilder(WSDbContext context)
        {
            _context = context;
            _tenantIdList = _context.Tenants.IgnoreQueryFilters().Select(x => x.Id).ToList();
        }

        public void Create()
        {
            CreateSystemParameter();
        }

        private void CreateSystemParameter()
        {
            /*
               * Có các trường value sau:
               * - Value (string)             - Type: 1 
               * - BoolValue (boolean)        - Type: 2
               * - NumberValue (number)       - Type: 3 
               * - DateValue (date)           - Type: 4 
               * - DateTimeValue (datetime)   - Type: 5 
               * - TimeValue (time)           - Type: 6 
            */
            var listSystemParameter = new List<SystemParameter>()
            { 
                new SystemParameter { Name = "Domain", Type = 1, OrdinalNumber = 1},
                new SystemParameter { Name = "ApplicationName", Type = 1, OrdinalNumber = 2},
                new SystemParameter { Name = "CompanyName",Type = 1, OrdinalNumber = 3},
                new SystemParameter { Name = "ResetDate", DateValue = DateOnly.FromDateTime(new DateTime(DateTime.Now.Year , 1, 1)), Type = 4, OrdinalNumber = 4},
                new SystemParameter { Name = "DeadlineDate", DateValue = DateOnly.FromDateTime(new DateTime(DateTime.Now.Year , 4, 1)), Type = 4, OrdinalNumber = 5},
                new SystemParameter { Name = "MaxFile", NumberValue = 50, Type = 3, OrdinalNumber = 6},
                new SystemParameter { Name = "FormatNumber", NumberValue = 2, Type = 3, OrdinalNumber = 7},
                new SystemParameter { Name = "FormatDate", Value = "dd/mm/yyyy", Type = 1, OrdinalNumber = 8},
                new SystemParameter { Name = "DefaultUnitMoney", Value = "VND", Type = 1, OrdinalNumber = 9},
                new SystemParameter { Name = "DefaultPerPage", NumberValue = 20, Type = 3, OrdinalNumber = 10},
                new SystemParameter { Name = "TokenId", Type = 1, OrdinalNumber = 11},
            };

            _tenantIdList.ForEach(item =>
            {
                listSystemParameter.ForEach(item2 =>
                {
                    AddSystemParameterIfNotExists(item2, item);
                });
                
            });
        }

        private void AddSystemParameterIfNotExists(SystemParameter system, int? tenantId)
        {
            if (_context.SystemParameters.IgnoreQueryFilters().Any(s => s.Name == system.Name && s.TenantId == tenantId))
            {
                return;
            }

            var sp = new SystemParameter
            {
                TenantId = tenantId,
                Name = system.Name,
                Value = system.Value,
                NumberValue = system.NumberValue,
                DateValue = system.DateValue,
                DateTimeValue = system.DateTimeValue,
                TimeValue = system.TimeValue,
                Type = system.Type,
                OrdinalNumber = system.OrdinalNumber,
            };

            _context.SystemParameters.Add(sp);
            _context.SaveChanges();
        }
    }
}
