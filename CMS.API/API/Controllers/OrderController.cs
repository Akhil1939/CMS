using CMS.Common.Models;
using CMS.Service.DTOs.Order;
using CMS.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CMS.API.Controllers;

public class OrderController(IOrderService orderService): BaseController
{
    [HttpPost]
    public async Task<IActionResult> CreateOrder([FromBody] AddOrderDTO dto, CancellationToken cancellationToken)
    {
        ApiResponse response = await orderService.AddOrderAsync(dto, cancellationToken);
        return ResponseHandler(response);
    }

    [HttpGet("order-by-table")]
    public async Task<IActionResult> GetOrderByTableIdAsync(int tableId, CancellationToken cancellationToken)
    {
        ApiResponse response = await orderService.GetOrderByTableIdAsync(tableId, cancellationToken);
        return ResponseHandler(response);
    }
}
