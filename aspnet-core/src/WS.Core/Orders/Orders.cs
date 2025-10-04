using System;
using System.ComponentModel.DataAnnotations;
using Abp.Domain.Entities.Auditing;
using WS.Authorization.Users;
using WS.OrderItems;
using System.Collections.Generic;
namespace WS.Orders
{
    public class Order : FullAuditedEntity<long>
    {
        [Required]
        [StringLength(50)]
        public virtual string OrderNumber { get; set; }

        public virtual DateTime OrderDate { get; set; }

        public virtual int Status { get; set; } // 0: Pending, 1: Confirmed, 2: Shipped, 3: Delivered, 4: Cancelled

       
        public virtual long CustomerId { get; set; }
        public virtual User Customer { get; set; }

        [StringLength(100)]
        public virtual string CustomerName { get; set; }

        [StringLength(100)]
        public virtual string CustomerEmail { get; set; }

        [StringLength(20)]
        public virtual string CustomerPhone { get; set; }

        // Address Info
        [StringLength(500)]
        public virtual string ShippingAddress { get; set; }

        [StringLength(500)]
        public virtual string BillingAddress { get; set; }

        // Financial Info
        public virtual decimal SubTotal { get; set; }

        public virtual decimal TaxAmount { get; set; }

        public virtual decimal ShippingFee { get; set; }

        public virtual decimal DiscountAmount { get; set; }

        public virtual decimal TotalAmount { get; set; }

        // Additional Info
        [StringLength(1000)]
        public virtual string Notes { get; set; }

        [StringLength(50)]
        public virtual string PaymentMethod { get; set; }

        public virtual int PaymentStatus { get; set; } // 0: Pending, 1: Paid, 2: Failed, 3: Refunded

        public virtual DateTime? ExpectedDeliveryDate { get; set; }

        
        public virtual ICollection<OrderItem> OrderItems { get; set; }

        public Order()
        {
            OrderItems = new List<OrderItem>();
        }
    }
}