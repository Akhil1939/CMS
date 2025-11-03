using System.Net;
using CMS.Common.Models;
using CMS.Service.DTOs.Menu;
using CMS.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;
using static CMS.Common.Constants.Constant;

namespace CMS.API.Controllers;

public class UserMenuController(IUserMenuService userMenuService): BaseController
{
    #region GetMenu
    [HttpGet]
    public async Task<IActionResult> GetMenu(int restaurantId, CancellationToken cancellationToken)
    {
        IEnumerable<MenuItemListDTO> menuItemLists = await userMenuService.GetMenuAsync(cancellationToken, restaurantId);
        return ResponseHandler(new ApiResponse()
            { Success = true, StatusCode = (int)HttpStatusCode.OK, Message = SuccessMessages.MenuFetchedSuccessfully, Data = menuItemLists });
    }   
    #endregion
}
