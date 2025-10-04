
using System;
using Abp.Application.Services.Dto;
namespace WS.Orders.Dtos
{
    public class GetOdersInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }
        public string OrderNumberFilter { get; set; }

        public string CustomerNameFilter { get; set; }
    
        public string OderNumberFilter { get; set; }

        public long? CustomerId { get; set; }

        public int? Status { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }
    }

}
 