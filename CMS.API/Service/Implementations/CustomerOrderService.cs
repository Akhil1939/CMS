using CMS.Repository.Criteria;
using CMS.Repository.Entities;
using CMS.Repository.Interfaces;
using CMS.Service.DTOs.CustomerOrder;
using CMS.Service.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Service.Common.Mappings;
using static CMS.Common.Constants.Constant;

namespace CMS.Service.Implementations;

public class CustomerOrderService(ICustomerOrderRepository repository, IWebHostEnvironment env, IEmailService emailService, IJwtService jwtService, ICookieService cookieService) : GenericService<CustomerOrder, CustomerOrderDTO>(repository), ICustomerOrderService
{
    #region AddCustomerToOrderAsync
    public async Task<int> AddCustomerToOrderAsync(CustomerOrderDTO dto, CancellationToken cancellationToken)
    {
        CustomerOrder customerOrder = MapperlyMapper.Map<CustomerOrderDTO, CustomerOrder>(dto);
        customerOrder.OTP = new Random().Next(1000, 9999).ToString();
        customerOrder.IsApplied = false;
        customerOrder.CreatedDate = DateTime.UtcNow;
        await AddAsync(customerOrder, false, cancellationToken);
        string emailTempletPath = Path.Combine(env.WebRootPath, "EmailTemplets", "CustomerOTPEmailTemplte.html");
        string messageTemplet = File.ReadAllText(emailTempletPath);
        string htmlBody = messageTemplet.Replace("{UserName}", dto.CustomerName)
                                        .Replace("{OTP}", customerOrder.OTP);
        await emailService.SendAsyncEmail(dto.CustomerEmail, "Registration OTP", htmlBody);

        return customerOrder.Id;
    }
    #endregion

    #region CheckCustomerOTP
    public async Task<string> CheckCustomerOTP(CustomerOTPDTO dto, CancellationToken cancellationToken)
    {
        CustomerOrder customerOrder = await GetFirstOrDefaultAsync(new Filters<CustomerOrder>()
        {
            Filter = x => x.Id == dto.CustomerOrderId && x.OTP == dto.OTP
        }
        , cancellationToken) ?? throw new NullReferenceException(ErrorMessages.ReEnterOTP);

        string customerToken = jwtService.GenerateCustomerToken(customerOrder.CustomerName, customerOrder.Id.ToString(), customerOrder.CustomerEmail);
        cookieService.SetCookie("CustomerToken", customerToken, DateTimeOffset.UtcNow.AddDays(3).DateTime);
        return customerToken;
    }
    #endregion

    #region AddOrderIdToCustomerOrder
    public async Task AddOrderIdToCustomerOrder(int customerOrderId, int orderId, CancellationToken cancellationToken)
    {
        await UpdateAsync(new Filters<CustomerOrder>() {
            Filter = x => x.Id == customerOrderId,
            UpdateExpression = SetPropertyCalls => SetPropertyCalls
                .SetProperty(co => co.OrderId, orderId)
        }, cancellationToken);
    }
    #endregion

    #region GenerateOTPById
    public async Task GenerateOTPById(int customerOrderId, CancellationToken cancellationToken)
    {
        CustomerOrder? customerOrder = await GetFirstOrDefaultAsync(customerOrderId, cancellationToken);
        if (customerOrder is not null)
        {
            customerOrder.OTP = new Random().Next(1000, 9999).ToString();
            await UpdateAsync(customerOrder, false, cancellationToken);
            string emailTempletPath = Path.Combine(env.WebRootPath, "EmailTemplets", "CustomerOTPEmailTemplte.html");
            string messageTemplet = File.ReadAllText(emailTempletPath);
            string htmlBody = messageTemplet.Replace("{UserName}", customerOrder.CustomerName)
                                            .Replace("{OTP}", customerOrder.OTP);
            await emailService.SendAsyncEmail(customerOrder.CustomerEmail, "Ratting", htmlBody);
        }
    }
    #endregion

    #region CheckIsDiscountApplicable
    public async Task<bool> CheckIsDiscountApplicable(string customerEmail, CancellationToken cancellationToken)
    {
        (long count, IEnumerable<CustomerOrder> customerOrders) = await GetAllAsyncWithCount(new Filters<CustomerOrder>()
        {
            Filter = x => x.CustomerEmail.ToLower().Equals(customerEmail.ToLower()) && !x.IsApplied
        }, cancellationToken);

        return count >= 5;
    }
    #endregion

    #region MarkCustomerOrderIsApplied
    public async Task MarkCustomerOrderIsApplied(string customerEmail, CancellationToken cancellationToken)
    {
        IEnumerable<CustomerOrder> customerOrders = await GetAllAsync(new Filters<CustomerOrder>()
        {
            Filter = x => x.CustomerEmail.ToLower().Equals(customerEmail.ToLower()) && !x.IsApplied
        }, cancellationToken);

        if (customerOrders == null || !customerOrders.Any())
            return;

        List<CustomerOrder> customerOrdersList = customerOrders.ToList();

        foreach (CustomerOrder order in customerOrdersList)
        {
            order.IsApplied = true;
            order.ModifiedDate = DateTime.UtcNow;
        }

        await UpdateRangeAsync(customerOrdersList, false, cancellationToken);

        return;
    }
    #endregion

    #region DeleteCustomerOrderByTableId
    public async Task DeleteCustomerOrderByTableId(int tableId, CancellationToken cancellationToken)
    {
        if(await AnyAsync(x => x.Order != null && x.Order.TableId == tableId && !x.Order.IsComplete, cancellationToken))
        {
            throw new NullReferenceException("Order on this table is not completed yet.");
        }
        await RemoveRangeAsync(new Filters<CustomerOrder>{
            Filter = x => x.Order != null && x.Order.TableId == tableId
        }, cancellationToken);
    }
    #endregion
}
