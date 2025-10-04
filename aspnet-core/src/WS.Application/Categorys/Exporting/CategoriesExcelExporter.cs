using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using WS.DataExporting.Excel.NPOI;
using WS.Categorys.Dtos;
using WS.Dto;
using WS.Storage;

namespace WS.Categorys.Exporting
{
    public class CategoriesExcelExporter : NpoiExcelExporterBase, ICategoriesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public CategoriesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
            ITempFileCacheManager tempFileCacheManager) :
    base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetCategoryForViewDto> categories)
        {
            return CreateExcelPackage(
                    "Categories.xlsx",
                    excelPackage =>
                    {

                        var sheet = excelPackage.CreateSheet(L("Categories"));

                        AddHeader(
                            sheet,
                        L("Name"),
                        L("Code"),
                        L("Description"),
                        L("Status"),
                        L("Type"),
                        L("Order"),
                        (L("CategoryGroup")) + L("Name")
                            );

                        AddObjects(
                            sheet, categories,
                        _ => _.Category.Name,
                        _ => _.Category.Code,
                        _ => _.Category.Description,
                        _ => _.Category.Status,
                        _ => _.Category.Type,
                        _ => _.Category.Order,
                        _ => _.CategoryGroupName
                            );

                    });

        }
    }
}