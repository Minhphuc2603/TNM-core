using System.Collections.Generic;
using WS.Categorys.Dtos;
using WS.Dto;

namespace WS.Categorys.Exporting
{
    public interface ICategoriesExcelExporter
    {
        FileDto ExportToFile(List<GetCategoryForViewDto> categories);
    }
}