using System.Net;
using CMS.Common.Models;
using CMS.Service.DTOs.CustomerOrder;
using CMS.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;
using static CMS.Common.Constants.Constant;

namespace CMS.API.Controllers;

public class CustomerOrderController(ICustomerOrderService customerOrderService): BaseController
{
    #region AddCustomerToOrder
    [HttpPost]
    public async Task<IActionResult> AddCustomerToOrder([FromBody] CustomerOrderDTO dto, CancellationToken cancellationToken)
    {
        int customerOrderId = await customerOrderService.AddCustomerToOrderAsync(dto, cancellationToken);
        return ResponseHandler( new ApiResponse()
            { StatusCode = (int)HttpStatusCode.OK, Success = true, Data = new { CustomerOrderId = customerOrderId }, Message = SuccessMessages.OTPSent });
    }
    #endregion

    #region CheckOTP
    [HttpPost("check-otp")]
    public async Task<IActionResult> CheckOTP([FromBody] CustomerOTPDTO dto, CancellationToken cancellationToken)
    {
        string customerToken = await customerOrderService.CheckCustomerOTP(dto, cancellationToken);
        return ResponseHandler(new ApiResponse()
            { Success = true, StatusCode = (int)HttpStatusCode.OK, Message = "OTP match success", Data = new { CustomerToken = customerToken } });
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


