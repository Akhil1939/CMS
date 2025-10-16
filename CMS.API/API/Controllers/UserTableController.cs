using CMS.Common.Models;
using CMS.Service.DTOs.UserTable;
using CMS.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CMS.API.Controllers;

public class UserTableController(IUserTableService userTableService, ITableService tableService): BaseController
{
    [HttpGet]
    public async Task<IActionResult> GetAllTables(int restaurantId, CancellationToken cancellationToken)
    {
        ApiResponse response = await tableService.GetAllTableAsync(restaurantId, cancellationToken);
        return ResponseHandler(response);
    }

    [HttpPost]
    public async Task<IActionResult> BookTable([FromBody] BookTableDTO dto, CancellationToken cancellationToken)
    {
        ApiResponse response = await userTableService.BookTableAsync(dto, cancellationToken);
        return ResponseHandler(response);
    }
}
