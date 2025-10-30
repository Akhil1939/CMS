using CMS.Common.Models;
using CMS.Repository.Entities;
using CMS.Service.DTOs.CustomerOrder;

namespace CMS.Service.Interfaces;

public interface ICustomerOrderService: IGenericService<CustomerOrder, CustomerOrderDTO>
{
    Task<ApiResponse> AddCustomerToOrderAsync(CustomerOrderDTO dto, CancellationToken cancellationToken);
    Task<ApiResponse> CheckCustomerOTP(CustomerOTPDTO dto, CancellationToken cancellationToken);
    Task AddOrderIdToCustomerOrder(int customerOrderId, int orderId, CancellationToken cancellationToken);
    Task GenerateOTPById(int customerOrderId, CancellationToken cancellationToken);
    Task<bool> CheckIsDiscountApplicable(string customerEmail, CancellationToken cancellationToken);
    Task MarkCustomerOrderIsApplied(string customerEmail, CancellationToken cancellationToken);
}
