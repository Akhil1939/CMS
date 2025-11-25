using CMS.Common.Models;
using CMS.Repository.Entities;
using CMS.Service.DTOs.Order;
using Microsoft.AspNetCore.Mvc;

namespace CMS.Service.Interfaces;

public interface IOrderService: IGenericService<Order, AddOrderDTO>
{
    Task<ApiResponse> AddOrderAsync([FromBody] AddOrderDTO dto, int customerOrderId, CancellationToken cancellationToken);
    Task<AddOrderDTO?> GetOrderByTableIdAsync(int tableId, CancellationToken cancellationToken);
    Task<BillDTO> GetOrderByOrderId(int orderId, CancellationToken cancellationToken);
    Task SendBillEmailAsync(int orderId, CancellationToken cancellationToken);
    Task MarkAsPaidAsync(int orderId, bool isDiscount, decimal totalAmount, CancellationToken cancellationToken);
    Task<long> GetTotalOrder(CancellationToken cancellationToken);
    Task<decimal> GetTotalRevenue(CancellationToken cancellationToken);
}
