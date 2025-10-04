using WS.Products.Dtos;

namespace WS.Products.Dtos
{
public class GetProductForEditOutputDto
{
    public CreateUpdateProductDto Product { get; set; }  
    public string CategoryName { get; set; }            
}
}