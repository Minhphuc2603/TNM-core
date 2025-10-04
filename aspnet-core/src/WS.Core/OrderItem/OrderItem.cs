using System;
using System.ComponentModel.DataAnnotations;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;
using WS.Orders;
using WS.Products;

namespace WS.OrderItems
{
    public class OrderItem : FullAuditedEntity<long>
    {
        public virtual long OrderId { get; set; }
        public virtual Order Order { get; set; }

        public virtual long ProductId { get; set; }
        public virtual Product Product { get; set; }

        [Required]
        [StringLength(100)]
        public virtual string ProductName { get; set; }

        [StringLength(50)]
        public virtual string ProductCode { get; set; }

        public virtual int Quantity { get; set; }

        public virtual decimal UnitPrice { get; set; }

        public virtual decimal TotalPrice { get; set; }

        
    }
}