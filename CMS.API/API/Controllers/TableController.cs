using System.Net;
using CMS.API.AuthenticationAttribute;
using CMS.Common.Models;
using CMS.Service.DTOs.Table;
using CMS.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;
using static CMS.Common.Constants.Constant;

namespace CMS.API.Controllers;

public class TableController(ITableService tableService) : BaseController
{
    #region GetTable
    [CustomAuthentication]
    [HttpGet]
    public async Task<IActionResult> GetTable([FromQuery]int restaurantId, [FromQuery] TableSearchDTO dto, CancellationToken cancellationToken)
    {
        (IEnumerable<TableDTO> tableList, long count) = await tableService.GetTableAsync(restaurantId, dto, cancellationToken);
        return ResponseHandler(new ApiResponse()
            { Success = true, Message = SuccessMessages.TableFetchedSuccessfully, StatusCode = (int)HttpStatusCode.OK, Data = new { tables = tableList, count } });
    }   
    #endregion

    #region AddTable
    [CustomAuthentication]
    [HttpPost]
    public async Task<IActionResult> AddTable([FromForm] TableDTO dto, CancellationToken cancellationToken)
    {
        await tableService.AddTableAsync(dto, cancellationToken);
        return ResponseHandler(new ApiResponse() { Success = true, Message = SuccessMessages.TableAddedSuccessfully, StatusCode = (int)HttpStatusCode.OK });
    }   
    #endregion

    #region EditTable
    [CustomAuthentication]
    [HttpPatch]
    public async Task<IActionResult> EditTable([FromForm] TableDTO dto, CancellationToken cancellationToken)
    {
        await tableService.EditTableAsync(dto, cancellationToken);
        return ResponseHandler(new ApiResponse() { Success = true, Message = SuccessMessages.TableEditedSuccessfully, StatusCode = (int)HttpStatusCode.OK });
    }   
    #endregion

    #region DeleteTable
    [CustomAuthentication]
    [HttpDelete]
    public async Task<IActionResult> DeleteTable(int tableId, CancellationToken cancellationToken)
    {
        await tableService.DeleteTableAsync(tableId, cancellationToken);
        return ResponseHandler(new ApiResponse() { Success = true, Message = SuccessMessages.TableDeletedSuccessfully, StatusCode = (int)HttpStatusCode.OK });
    }   
    #endregion
}
