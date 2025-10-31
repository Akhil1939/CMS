using System.Net;
using CMS.Common.Models;
using CMS.Service.DTOs.Table;
using CMS.Service.DTOs.UserTable;
using CMS.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;
using static CMS.Common.Constants.Constant;

namespace CMS.API.Controllers;

public class UserTableController(IUserTableService userTableService, ITableService tableService): BaseController
{
    #region GetAllTables
    [HttpGet]
    public async Task<IActionResult> GetAllTables(int restaurantId, CancellationToken cancellationToken)
    {
        (IEnumerable<TableDTO> tableList, long count) = await tableService.GetAllTableAsync(restaurantId, cancellationToken);
        return ResponseHandler(new ApiResponse()
            { Success = true, Message = SuccessMessages.TableFetchedSuccessfully, StatusCode = (int)HttpStatusCode.OK, Data = new { tables = tableList, count } });
    }   
    #endregion

    #region BookTable
    [HttpPost]
    public async Task<IActionResult> BookTable([FromBody] BookTableDTO dto, CancellationToken cancellationToken)
    {
        await userTableService.BookTableAsync(dto, cancellationToken);
        return ResponseHandler(new ApiResponse() { Success = true, Message = SuccessMessages.TableBookedSuccessfully, StatusCode = (int)HttpStatusCode.OK });
    }   
    #endregion

    #region GetAvailableSlots
    [HttpGet("available-slots")]
    public async Task<IActionResult> GetAvailableSlots( [FromQuery] int restaurantId, [FromQuery] int tableId, [FromQuery] DateOnly bookingDate, CancellationToken cancellationToken)
    {
        IEnumerable<TimeSlot> bookedSlots = await userTableService.GetAvailableSlotsAsync(restaurantId, tableId, bookingDate, cancellationToken);
        return ResponseHandler(new ApiResponse()
            { Success = true, Message = SuccessMessages.AvailableSlotsFetchSuccessfully, Data = bookedSlots, StatusCode = (int)HttpStatusCode.OK });
    }   
    #endregion
}
