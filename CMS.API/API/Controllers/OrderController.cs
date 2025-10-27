using CMS.Common.Models;
using CMS.Service.DTOs.Order;
using CMS.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CMS.API.Controllers;

public class OrderController(IOrderService orderService, IJwtService jwtService): BaseController
{
    [HttpPost]
    public async Task<IActionResult> CreateOrder([FromBody] AddOrderDTO dto, CancellationToken cancellationToken)
    {
        string customerToken = Request.Cookies["CustomerToken"]!;
        int customerOrderId = Int32.Parse(jwtService.GetClaimValue(Request.Cookies["CustomerToken"]!, "CustomerOrderID"));
        ApiResponse response = await orderService.AddOrderAsync(dto, customerOrderId, cancellationToken);
        return ResponseHandler(response);
    }

    [HttpGet("order-by-table")]
    public async Task<IActionResult> GetOrderByTableIdAsync(int tableId, CancellationToken cancellationToken)
    {
        ApiResponse response = await orderService.GetOrderByTableIdAsync(tableId, cancellationToken);
        return ResponseHandler(response);
    }
}
