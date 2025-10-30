using CMS.Common.Models;
using CMS.Service.DTOs.CustomerOrder;
using CMS.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CMS.API.Controllers;

public class CustomerOrderController(ICustomerOrderService customerOrderService): BaseController
{
    #region AddCustomerToOrder
    [HttpPost]
    public async Task<IActionResult> AddCustomerToOrder([FromBody] CustomerOrderDTO dto, CancellationToken cancellationToken)
    {
        ApiResponse response = await customerOrderService.AddCustomerToOrderAsync(dto, cancellationToken);
        return ResponseHandler(response);
    }
    #endregion

    #region CheckOTP
    [HttpPost("check-otp")]
    public async Task<IActionResult> CheckOTP([FromBody] CustomerOTPDTO dto, CancellationToken cancellationToken)
    {
        ApiResponse response = await customerOrderService.CheckCustomerOTP(dto, cancellationToken);
        if (response.Success && response.Data != null)
        {
            string? customerToken = response.Data.GetType().GetProperty("CustomerToken")?.GetValue(response.Data)?.ToString();
            if (!string.IsNullOrEmpty(customerToken))
            {
                SetCookie("CustomerToken", customerToken);
            }
        }
        return ResponseHandler(response);
    }
    #endregion

    private void SetCookie(string name, string value)
    {
        Response.Cookies.Append(name, value, new CookieOptions
        {
            HttpOnly = false,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Expires = DateTimeOffset.UtcNow.AddDays(3)
        });
    }
}


