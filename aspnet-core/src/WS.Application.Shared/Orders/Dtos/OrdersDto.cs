using System;
using System.Collections.Generic;
using Abp.Application.Services.Dto;

namespace WS.Orders.Dtos
{
    public class OrderDto : FullAuditedEntityDto<long>
    {
        public string OrderNumber { get; set; }

        public DateTime OrderDate { get; set; }

        public int Status { get; set; }
        public string StatusText { get; set; }

        public long CustomerId { get; set; }
        public string CustomerName { get; set; }
        public string CustomerEmail { get; set; }
        public string CustomerPhone { get; set; }

        public string ShippingAddress { get; set; }
        public string BillingAddress { get; set; }

        public decimal SubTotal { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal ShippingFee { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal TotalAmount { get; set; }

        public string Notes { get; set; }
        public string PaymentMethod { get; set; }
        public int PaymentStatus { get; set; }
        public string PaymentStatusText { get; set; }
        public DateTime? ExpectedDeliveryDate { get; set; }

        public List<OrderItemDto> OrderItems { get; set; }
    }
}