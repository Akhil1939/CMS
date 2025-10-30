using System.Net;
using System.Security.Cryptography.X509Certificates;
using CMS.Common.Models;
using CMS.Repository.Criteria;
using CMS.Repository.Entities;
using CMS.Repository.Interfaces;
using CMS.Service.DTOs.CustomerOrder;
using CMS.Service.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Service.Common.Mappings;

namespace CMS.Service.Implementations;

public class CustomerOrderService(ICustomerOrderRepository repository, IWebHostEnvironment env, IEmailService emailService, IJwtService jwtService) : GenericService<CustomerOrder, CustomerOrderDTO>(repository), ICustomerOrderService
{
    #region AddCustomerToOrderAsync
    public async Task<ApiResponse> AddCustomerToOrderAsync(CustomerOrderDTO dto, CancellationToken cancellationToken)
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

        return new ApiResponse()
        {
            StatusCode = (int)HttpStatusCode.OK,
            Success = true,
            Data = new { CustomerOrderId = customerOrder.Id },
            Message = "Otp sent on email"
        };
    }
    #endregion

    #region CheckCustomerOTP
    public async Task<ApiResponse> CheckCustomerOTP(CustomerOTPDTO dto, CancellationToken cancellationToken)
    {
        CustomerOrder? customerOrder = await GetFirstOrDefaultAsync(new Filters<CustomerOrder>()
        {
            Filter = x => x.Id == dto.CustomerOrderId && x.OTP == dto.OTP
        }
            , cancellationToken);

        if (customerOrder is not null)
        {
            string customerToken = jwtService.GenerateCustomerToken(customerOrder.CustomerName, customerOrder.Id.ToString(), customerOrder.CustomerEmail);
            return new ApiResponse()
            {
                Success = true,
                StatusCode = (int)HttpStatusCode.OK,
                Message = "OTP match success",
                Data = new { CustomerToken = customerToken }
            };
        }
        return new ApiResponse()
        {
            Success = false,
            StatusCode = (int)HttpStatusCode.BadRequest,
            Message = "Re enter OTP"
        };
    }
    #endregion

    #region AddOrderIdToCustomerOrder
    public async Task AddOrderIdToCustomerOrder(int customerOrderId, int orderId, CancellationToken cancellationToken)
    {
        CustomerOrder? customerOrder = await GetFirstOrDefaultAsync(customerOrderId, cancellationToken);
        if (customerOrder is not null)
        {
            customerOrder.OrderId = orderId;
            await UpdateAsync(customerOrder, false, cancellationToken);
        }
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
}
