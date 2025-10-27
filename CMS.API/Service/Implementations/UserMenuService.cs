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
    #region GetMenuAsync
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
                        IsActive = mi.IsActive,
                        Rattings = mi.Rattings.Select(r => new Rating(){
                            Score = r.Score
                        }).ToList()
                    }).ToList()
                }
            },
            cancellationToken
        );
        menus = menus.ToList();

        IEnumerable<MenuItemListDTO> menuItemLists = MapperlyMapper.Map<Menu, MenuItemListDTO>(menus);

        menuItemLists = menuItemLists.Select(menuDto => {
            Menu m = menus.FirstOrDefault(m => m.Id == menuDto.MenuId)!;
            if(m != null)
            {
                menuDto.MenuItems = menuDto.MenuItems.Select(itemDto => {
                    MenuItem mi = m.MenuItems.FirstOrDefault(mi => mi.Id == itemDto.MenuItemId)!;
                    if(mi != null && mi.Rattings != null && mi.Rattings.Count > 0)
                    {
                        itemDto.AvgRating = mi.Rattings.Average(r => r.Score);
                    }
                    else
                    {
                        itemDto.AvgRating = 0;
                    }
                    return itemDto;
                }).ToList();
            }
            return menuDto;
        }).ToList();

        return new ApiResponse()
        {
            Success = true,
            StatusCode = (int)HttpStatusCode.OK,
            Message = "Menu fetched successfully",
            Data = menuItemLists
        };
    }        
    #endregion

    private static string GenerateImageUrl(string? imageFileName, IHttpContextAccessor httpContext)
    {
        if (string.IsNullOrEmpty(imageFileName))
            return $"/MenuItemImages/defaultMenuItem.jfif";

        return $"/MenuItemImages/{imageFileName}";
    }
}
