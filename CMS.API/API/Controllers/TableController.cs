using CMS.API.AuthenticationAttribute;
using CMS.Common.Models;
using CMS.Service.DTOs.Table;
using CMS.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CMS.API.Controllers;

public class TableController(ITableService tableService) : BaseController
{
    #region GetTable
    [CustomAuthentication]
    [HttpGet]
    public async Task<IActionResult> GetTable([FromQuery]int restaurantId, [FromQuery] TableSearchDTO dto, CancellationToken cancellationToken)
    {
        ApiResponse response = await tableService.GetTableAsync(restaurantId, dto, cancellationToken);
        return ResponseHandler(response);
    }   
    #endregion

    #region AddTable
    [CustomAuthentication]
    [HttpPost]
    public async Task<IActionResult> AddTable([FromForm] TableDTO dto, CancellationToken cancellationToken)
    {
        ApiResponse response = await tableService.AddTableAsync(dto, cancellationToken);
        return ResponseHandler(response);
    }   
    #endregion

    #region EditTable
    [CustomAuthentication]
    [HttpPatch]
    public async Task<IActionResult> EditTable([FromForm] TableDTO dto, CancellationToken cancellationToken)
    {
        ApiResponse response = await tableService.EditTableAsync(dto, cancellationToken);
        return ResponseHandler(response);
    }   
    #endregion

    #region DeleteTable
    [CustomAuthentication]
    [HttpDelete]
    public async Task<IActionResult> DeleteTable(int tableId, CancellationToken cancellationToken)
    {
        ApiResponse response = await tableService.DeleteTableAsync(tableId, cancellationToken);
        return ResponseHandler(response);
    }   
    #endregion
}
