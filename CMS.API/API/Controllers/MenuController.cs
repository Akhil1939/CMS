using System.Net;
using CMS.API.AuthenticationAttribute;
using CMS.Common.Models;
using CMS.Service.DTOs.Menu;
using CMS.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;
using static CMS.Common.Constants.Constant;

namespace CMS.API.Controllers;

public class MenuController(IMenuService menuService, IMenuItemService menuItemService) : BaseController
{
    #region GetMenu
    [CustomAuthentication]
    [HttpGet]
    public async Task<IActionResult> GetMenu(CancellationToken cancellationToken)
    {
        IEnumerable<MenuItemListDTO> menuItemLists = await menuService.GetMenuAsync(Request.Headers["RefreshToken"].FirstOrDefault()!, cancellationToken);
        return ResponseHandler(new ApiResponse()
        { Success = true, StatusCode = (int)HttpStatusCode.OK, Message = "Menu fetched successfully", Data = menuItemLists });
    }        
    #endregion

    #region GetMenuList
    [CustomAuthentication]
    [HttpGet("menuList")]
    public async Task<IActionResult> GetMenuList(CancellationToken cancellationToken)
    {
        IEnumerable<MenuDTO> menuList = await menuService.GetAllMenuAsync(Request.Headers["RefreshToken"].FirstOrDefault()!, cancellationToken);
        return ResponseHandler(new ApiResponse()
            { Success = true, StatusCode = (int)HttpStatusCode.OK, Message = SuccessMessages.MenuFetchedSuccessfully, Data = menuList });
    }   
    #endregion

    #region AddMenuItem
    [CustomAuthentication]
    [HttpPost("menuItem")]
    public async Task<IActionResult> AddMenuItem(MenuItemDTO dto, CancellationToken cancellationToken)
    {
        await menuItemService.AddMenuItemAsync(dto, cancellationToken);
        return ResponseHandler(new ApiResponse()
            { Success = true, StatusCode = (int)HttpStatusCode.OK, Message = SuccessMessages.MenuItemAddedSuccessfully });
    }   
    #endregion

    #region EditMenuItem
    [CustomAuthentication]
    [HttpPatch("menuItem")]
    public async Task<IActionResult> EditMenuItem(MenuItemDTO dto, CancellationToken cancellationToken)
    {
        await menuItemService.EditMenuItemAsync(dto, cancellationToken);
        return ResponseHandler(new ApiResponse()
            { Success = true, StatusCode = (int)HttpStatusCode.OK, Message = SuccessMessages.MenuItemEditedSuccessfully });
    }   
    #endregion

    #region DeleteMenuItem
    [CustomAuthentication]
    [HttpDelete("menuItem")]
    public async Task<IActionResult> DeleteMenuItem(int menuItemId, CancellationToken cancellationToken)
    {
        await menuItemService.DeleteMenuItemAsync(menuItemId, cancellationToken);
        return ResponseHandler(new ApiResponse()
            { Success = true, StatusCode = (int)HttpStatusCode.OK, Message = SuccessMessages.MenuItemDeletedSuccessfully });
    }   
    #endregion

    #region AddMenu
    [CustomAuthentication]
    [HttpPost]
    public async Task<IActionResult> AddMenu(MenuItemListDTO dto, CancellationToken cancellationToken)
    {
        await menuService.AddMenuAsync(dto, cancellationToken);
        return ResponseHandler(new ApiResponse() { Success = true, StatusCode = (int)HttpStatusCode.OK, Message = SuccessMessages.MenuAddedSuccessfully });
    }   
    #endregion

    #region EditMenu
    [CustomAuthentication]
    [HttpPatch]
    public async Task<IActionResult> EditMenu(MenuItemListDTO dto, CancellationToken cancellationToken)
    {
        await menuService.EditMenuAsync(dto, cancellationToken);
        return ResponseHandler(new ApiResponse() { Success = true, StatusCode = (int)HttpStatusCode.OK, Message = SuccessMessages.MenuEditdSuccessfully });
    }   
    #endregion

    #region DeleteMenu
    [CustomAuthentication]
    [HttpDelete]
    public async Task<IActionResult> DeleteMenu(int menuId, CancellationToken cancellationToken)
    {
        await menuService.DeleteMenuAsync(menuId, cancellationToken);
        return ResponseHandler(new ApiResponse() { Success = true, StatusCode = (int)HttpStatusCode.OK, Message = SuccessMessages.MenuDeletedSuccessfully });
    }    
    #endregion

    #region EditIsActive
    [CustomAuthentication]
    [HttpPatch("isActive")]
    public async Task<IActionResult> EditIsActive(int menuId, CancellationToken cancellationToken)
    {
        bool activity = await menuService.ChangeMenuActive(menuId, cancellationToken);
        return ResponseHandler(new ApiResponse()
            { Success = true, StatusCode = (int)HttpStatusCode.OK, Message = activity ? SuccessMessages.MenuIsInActive : SuccessMessages.MenuIsActive });
    }   
    #endregion
}
