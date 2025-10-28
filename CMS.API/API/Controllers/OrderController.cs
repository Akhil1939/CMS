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

    [HttpGet("order-by-orderid")]
    public async Task<IActionResult> GetOrderByOrderId(int orderId, CancellationToken cancellationToken)
    {
        ApiResponse response = await orderService.GetOrderByOrderId(orderId, cancellationToken);
        return ResponseHandler(response);
    }

    [HttpGet("get-bill-email")]
    public async Task<IActionResult> GetBillInEmail(int orderId, CancellationToken cancellationToken)
    {
        ApiResponse response = await orderService.SendBillEmailAsync(orderId, cancellationToken);
        return ResponseHandler(response);
    }

    [HttpPost("mark-as-paid")]
    public async Task<IActionResult> MarkAsPaid([FromQuery] int orderId, [FromQuery] bool isDiscount, [FromQuery] decimal totalAmount, CancellationToken cancellationToken)
    {
        ApiResponse response = await orderService.MarkAsPaidAsync(orderId, isDiscount, totalAmount, cancellationToken);
        return ResponseHandler(response);
    }
}
