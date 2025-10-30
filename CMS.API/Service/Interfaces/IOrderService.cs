using CMS.Common.Models;
using CMS.Repository.Entities;
using CMS.Service.DTOs.Order;
using Microsoft.AspNetCore.Mvc;

namespace CMS.Service.Interfaces;

public interface IOrderService: IGenericService<Order, AddOrderDTO>
{
    Task<ApiResponse> AddOrderAsync([FromBody] AddOrderDTO dto, int customerOrderId, CancellationToken cancellationToken);
    Task<ApiResponse> GetOrderByTableIdAsync(int tableId, CancellationToken cancellationToken);
    Task<ApiResponse> GetOrderByOrderId(int orderId, CancellationToken cancellationToken);
    Task<ApiResponse> SendBillEmailAsync(int orderId, CancellationToken cancellationToken);
    Task<ApiResponse> MarkAsPaidAsync(int orderId, bool isDiscount, decimal totalAmount, CancellationToken cancellationToken);
}
