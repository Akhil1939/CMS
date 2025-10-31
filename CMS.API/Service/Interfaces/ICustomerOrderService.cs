using CMS.Repository.Entities;
using CMS.Service.DTOs.CustomerOrder;

namespace CMS.Service.Interfaces;

public interface ICustomerOrderService: IGenericService<CustomerOrder, CustomerOrderDTO>
{
    Task<int> AddCustomerToOrderAsync(CustomerOrderDTO dto, CancellationToken cancellationToken);
    Task<string> CheckCustomerOTP(CustomerOTPDTO dto, CancellationToken cancellationToken);
    Task AddOrderIdToCustomerOrder(int customerOrderId, int orderId, CancellationToken cancellationToken);
    Task GenerateOTPById(int customerOrderId, CancellationToken cancellationToken);
    Task<bool> CheckIsDiscountApplicable(string customerEmail, CancellationToken cancellationToken);
    Task MarkCustomerOrderIsApplied(string customerEmail, CancellationToken cancellationToken);
    Task DeleteCustomerOrderByTableId(int tableId, CancellationToken cancellationToken);
}
