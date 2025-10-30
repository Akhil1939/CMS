using CMS.Common.Models;
using CMS.Service.DTOs.UserTable;
using CMS.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CMS.API.Controllers;

public class UserTableController(IUserTableService userTableService, ITableService tableService): BaseController
{
    #region GetAllTables
    [HttpGet]
    public async Task<IActionResult> GetAllTables(int restaurantId, CancellationToken cancellationToken)
    {
        ApiResponse response = await tableService.GetAllTableAsync(restaurantId, cancellationToken);
        return ResponseHandler(response);
    }   
    #endregion

    #region BookTable
    [HttpPost]
    public async Task<IActionResult> BookTable([FromBody] BookTableDTO dto, CancellationToken cancellationToken)
    {
        ApiResponse response = await userTableService.BookTableAsync(dto, cancellationToken);
        return ResponseHandler(response);
    }   
    #endregion

    #region GetAvailableSlots
    [HttpGet("available-slots")]
    public async Task<IActionResult> GetAvailableSlots( [FromQuery] int restaurantId, [FromQuery] int tableId, [FromQuery] DateOnly bookingDate, CancellationToken cancellationToken)
    {
        ApiResponse response = await userTableService.GetAvailableSlotsAsync(restaurantId, tableId, bookingDate, cancellationToken);
        return ResponseHandler(response);
    }   
    #endregion
}
