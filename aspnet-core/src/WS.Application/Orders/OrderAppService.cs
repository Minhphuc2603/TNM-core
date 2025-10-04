using System;
using System.Linq;
using System.Threading.Tasks;
using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.Linq.Extensions;
using Microsoft.EntityFrameworkCore;
using WS.Authorization;
using WS.Orders;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using Abp.Application.Services.Dto;
using WS.Orders.Dtos;


namespace WS.Orders
{
    public class OrderAppService : WSAppServiceBase, IOrderAppService
    {
        private readonly IRepository<Order, long> _orderRepository;
        public OrderAppService(IRepository<Order, long> _orderRepository)
        {
            _orderRepository = _orderRepository;
        }
        public virtual async Task<PagedResultDto<OrderDto>> GetOrders(GetOdersInput input)
        {
            var query = _orderRepository.GetAll()
            .Include(o => o.Customer)
            .Include(o => o.OrderItems)
            .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e =>
                    e.OrderNumber.ToLower().Contains(input.Filter.ToLower()) ||
                    e.CustomerName.ToLower().Contains(input.Filter.ToLower()) ||
                    e.CustomerEmail.ToLower().Contains(input.Filter.ToLower()))
            .WhereIf(!string.IsNullOrWhiteSpace(input.OrderNumberFilter), e =>
                    e.OrderNumber.ToLower().Contains(input.OrderNumberFilter.ToLower()))
                .WhereIf(input.CustomerId.HasValue, e => e.CustomerId == input.CustomerId)
                .WhereIf(!string.IsNullOrWhiteSpace(input.CustomerNameFilter), e =>
                    e.CustomerName.ToLower().Contains(input.CustomerNameFilter.ToLower()))
                .WhereIf(input.Status.HasValue, e => e.Status == input.Status)
                .WhereIf(input.StartDate.HasValue, e => e.OrderDate >= input.StartDate)
                .WhereIf(input.EndDate.HasValue, e => e.OrderDate <= input.EndDate);


            var paged = query
             .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var order = await paged.ToListAsync();
            var orderCount = await query.CountAsync();
            var orderDto = ObjectMapper.Map<List<OrderDto>>(order);
            foreach (var orders in orderDto)
            {
                orders.StatusText = GetStatusText(orders.Status);
                orders.PaymentStatusText = GetPaymentStatusText(orders.PaymentStatus);
            }
            return new PagedResultDto<OrderDto>(orderCount, orderDto);
        }
        private string GetStatusText(int status)
        {
            return status switch
            {
                0 => "Chờ xử lý",
                1 => "Đã xác nhận",
                2 => "Đang giao",
                3 => "Đã giao",
                4 => "Đã hủy",
                _ => "Không xác định"
            };
        }

        private string GetPaymentStatusText(int paymentStatus)
        {
            return paymentStatus switch
            {
                0 => "Chờ thanh toán",
                1 => "Đã thanh toán",
                2 => "Thanh toán thất bại",
                3 => "Đã hoàn tiền",
                _ => "Không xác định"
            };
        }
    }
}