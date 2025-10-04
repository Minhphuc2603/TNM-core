using System;
using WS.Products.Dtos;
using Abp.Application.Services.Dto;

namespace WS.Orders.Dtos
{
    public class OrderItemDto : FullAuditedEntityDto<long>
    {
        public long OrderId { get; set; }
        public long ProductId { get; set; }
        public string ProductName { get; set; }
        public string ProductCode { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }
        
      
        public string ProductImageUrl { get; set; }
        public string ProductUnit { get; set; }
    }
}