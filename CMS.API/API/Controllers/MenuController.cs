using CMS.API.AuthenticationAttribute;
using CMS.Common.Models;
using CMS.Service.DTOs.Menu;
using CMS.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CMS.API.Controllers;

public class MenuController(IMenuService menuService, IMenuItemService menuItemService) : BaseController
{
    #region GetMenu
    [CustomAuthentication]
    [HttpGet]
    public async Task<IActionResult> GetMenu(CancellationToken cancellationToken)
    {
        ApiResponse response = await menuService.GetMenuAsync(Request.Headers["RefreshToken"].FirstOrDefault()!, cancellationToken);
        return ResponseHandler(response);
    }        
    #endregion

    #region GetMenuList
    [CustomAuthentication]
    [HttpGet("menuList")]
    public async Task<IActionResult> GetMenuList(CancellationToken cancellationToken)
    {
        ApiResponse response = await menuService.GetAllMenuAsync(Request.Headers["RefreshToken"].FirstOrDefault()!, cancellationToken);
        return ResponseHandler(response);
    }   
    #endregion

    #region AddMenuItem
    [CustomAuthentication]
    [HttpPost("menuItem")]
    public async Task<IActionResult> AddMenuItem(MenuItemDTO dto, CancellationToken cancellationToken)
    {
        ApiResponse response = await menuItemService.AddMenuItemAsync(dto, cancellationToken);
        return ResponseHandler(response);
    }   
    #endregion

    #region EditMenuItem
    [CustomAuthentication]
    [HttpPatch("menuItem")]
    public async Task<IActionResult> EditMenuItem(MenuItemDTO dto, CancellationToken cancellationToken)
    {
        ApiResponse response = await menuItemService.EditMenuItemAsync(dto, cancellationToken);
        return ResponseHandler(response);
    }   
    #endregion

    #region DeleteMenuItem
    [CustomAuthentication]
    [HttpDelete("menuItem")]
    public async Task<IActionResult> DeleteMenuItem(int menuItemId, CancellationToken cancellationToken)
    {
        ApiResponse response = await menuItemService.DeleteMenuItemAsync(menuItemId, cancellationToken);
        return ResponseHandler(response);
    }   
    #endregion

    #region AddMenu
    [CustomAuthentication]
    [HttpPost]
    public async Task<IActionResult> AddMenu(MenuItemListDTO dto, CancellationToken cancellationToken)
    {
        ApiResponse response = await menuService.AddMenuAsync(dto, cancellationToken);
        return ResponseHandler(response);
    }   
    #endregion

    #region EditMenu
    [CustomAuthentication]
    [HttpPatch]
    public async Task<IActionResult> EditMenu(MenuItemListDTO dto, CancellationToken cancellationToken)
    {
        ApiResponse response = await menuService.EditMenuAsync(dto, cancellationToken);
        return ResponseHandler(response);
    }   
    #endregion

    #region DeleteMenu
    [CustomAuthentication]
    [HttpDelete]
    public async Task<IActionResult> DeleteMenu(int menuId, CancellationToken cancellationToken)
    {
        ApiResponse response = await menuService.DeleteMenuAsync(menuId, cancellationToken);
        return ResponseHandler(response);
    }    
    #endregion

    #region EditIsActive
    [CustomAuthentication]
    [HttpPatch("isActive")]
    public async Task<IActionResult> EditIsActive(int menuId, CancellationToken cancellationToken)
    {
        ApiResponse response = await menuService.ChangeMenuActive(menuId, cancellationToken);
        return ResponseHandler(response);
    }   
    #endregion
}
