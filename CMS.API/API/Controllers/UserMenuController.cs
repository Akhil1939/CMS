using CMS.Common.Models;
using CMS.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CMS.API.Controllers;

public class UserMenuController(IUserMenuService userMenuService): BaseController
{
    [HttpGet]
    public async Task<IActionResult> GetMenu(int restaurantId, CancellationToken cancellationToken)
    {
        ApiResponse response = await userMenuService.GetMenuAsync(cancellationToken, restaurantId);
        return ResponseHandler(response);
    }
}
