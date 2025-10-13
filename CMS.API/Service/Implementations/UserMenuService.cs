using System.Net;
using CMS.Common.Models;
using CMS.Repository.Criteria;
using CMS.Repository.Entities;
using CMS.Repository.Interfaces;
using CMS.Service.DTOs.Menu;
using CMS.Service.Interfaces;
using Microsoft.AspNetCore.Http;
using Service.Common.Mappings;

namespace CMS.Service.Implementations;

public class UserMenuService(IMenuRepository repository, IHttpContextAccessor httpContextAccessor) : GenericService<Menu, MenuItemListDTO>(repository), IUserMenuService
{
    public async Task<ApiResponse> GetMenuAsync(CancellationToken cancellationToken, int restaurantId = 1)
    {
        (long count, IEnumerable<Menu> menus) = await GetAllAsyncWithCount(
            new Filters<Menu>()
            {
                Filter = x => x.RestaurantId == restaurantId && !x.IsDeleted,
                Select = x => new()
                {
                    Id = x.Id,
                    RestaurantId = x.RestaurantId,
                    Title = x.Title,
                    Description = x.Description,
                    IsActive = x.IsActive,
                    MenuItems = x.MenuItems.Select(mi => new MenuItem()
                    {
                        Id = mi.Id,
                        MenuId = mi.MenuId,
                        Name = mi.Name,
                        Description = mi.Description,
                        Price = mi.Price,
                        ImageURL = GenerateImageUrl(mi.ImageURL, httpContextAccessor),
                        IsActive = mi.IsActive
                    }).ToList()
                }
            },
            cancellationToken
        );

        IEnumerable<MenuItemListDTO> menuItemLists = MapperlyMapper.Map<Menu, MenuItemListDTO>(menus);

        return new ApiResponse()
        {
            Success = true,
            StatusCode = (int)HttpStatusCode.OK,
            Message = "Menu fetched successfully",
            Data = menuItemLists
        };
    }

    private static string GenerateImageUrl(string? imageFileName, IHttpContextAccessor httpContext)
    {
        if (string.IsNullOrEmpty(imageFileName))
            return $"/MenuItemImages/defaultMenuItem.jfif";

        return $"/MenuItemImages/{imageFileName}";
    }
}
