using System.Net;
using System.Security.Cryptography.X509Certificates;
using CMS.Common.Models;
using CMS.Repository.Criteria;
using CMS.Repository.Entities;
using CMS.Repository.Interfaces;
using CMS.Service.DTOs.Menu;
using CMS.Service.Interfaces;
using Microsoft.AspNetCore.Http;
using Riok.Mapperly.Abstractions;
using Service.Common.Mappings;

namespace CMS.Service.Implementations;

public class MenuService(IMenuRepository repository, IJwtService jwtService, IMenuItemService menuItemService, IHttpContextAccessor httpContextAccessor) : GenericService<Menu, MenuItemListDTO>(repository), IMenuService
{
    #region GetMenuAsync
    public async Task<ApiResponse> GetMenuAsync(string token, CancellationToken cancellationToken)
    {
        int userId = Int32.Parse(jwtService.GetClaimValue(token, "UserID"));
        (long count, IEnumerable<Menu> menus) = await GetAllAsyncWithCount(
            new Filters<Menu>()
            {
                Filter = x => x.Restaurant.OwnerId == userId && !x.IsDeleted,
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
    #endregion

    #region AddMenuAsync
    public async Task<ApiResponse> AddMenuAsync(MenuItemListDTO dto, CancellationToken cancellationToken)
    {
        bool check = await AnyAsync(x => x.Title.ToLower().Equals(dto.MenuName.ToLower()) && !x.IsDeleted, cancellationToken);
        if (check)
        {
            return new ApiResponse()
            {
                Success = false,
                StatusCode = (int)HttpStatusCode.BadRequest,
                Message = "Menu with this name already exists"
            };
        }
        Menu menu = MapperlyMapper.Map<MenuItemListDTO, Menu>(dto);
        menu.CreatedDate = DateTime.UtcNow;
        await AddAsync(menu, false, cancellationToken);
        return new ApiResponse()
        {
            Success = true,
            StatusCode = (int)HttpStatusCode.OK,
            Message = "Menu added successfully"
        };
    }   
    #endregion

    #region EditMenuAsync
    public async Task<ApiResponse> EditMenuAsync(MenuItemListDTO dto, CancellationToken cancellationToken)
    {
        bool check = await AnyAsync(x => x.Title.ToLower().Equals(dto.MenuName.ToLower()) && !x.IsDeleted && x.Id != dto.MenuId, cancellationToken);
        if (check)
        {
            return new ApiResponse()
            {
                Success = false,
                StatusCode = (int)HttpStatusCode.BadRequest,
                Message = "Menu with this name already exists"
            };
        }
        Menu menu = MapperlyMapper.Map<MenuItemListDTO, Menu>(dto);
        menu.Id = dto.MenuId;
        menu.ModifiedDate = DateTime.UtcNow;
        await UpdateAsync(dto.MenuId, dto, false, cancellationToken);
        return new ApiResponse()
        {
            Success = true,
            StatusCode = (int)HttpStatusCode.OK,
            Message = "Menu edited successfully"
        };
    }        
    #endregion

    #region ChangeMenuActive
    public async Task<ApiResponse> ChangeMenuActive(int menuId, CancellationToken cancellationToken)
    {
        Menu? menu = await GetFirstOrDefaultAsync(menuId, cancellationToken);
        if (menu is not null)
        {
            menu.IsActive = !menu.IsActive;
            await UpdateAsync(menu, false, cancellationToken);
            return new ApiResponse()
            {
                Success = true,
                StatusCode = (int)HttpStatusCode.OK,
                Message = "Menu is active"
            };
        }
        return new ApiResponse()
        {
            Success = false,
            StatusCode = (int)HttpStatusCode.BadRequest,
            Message = "Menu with this id does'nt exists"
        };
    }        
    #endregion

    #region DeleteMenuAsync
    public async Task<ApiResponse> DeleteMenuAsync(int menuId, CancellationToken cancellationToken)
    {
        bool check = await AnyAsync(x => x.Id == menuId, cancellationToken);
        if (!check)
        {
            return new ApiResponse()
            {
                Success = false,
                StatusCode = (int)HttpStatusCode.NotFound,
                Message = "Id not present"
            };
        }
        await menuItemService.DeleteMenuItemsByMenuId(menuId, cancellationToken);
        await RemoveAsync(menuId, cancellationToken);
        return new ApiResponse()
        {
            Success = true,
            StatusCode = (int)HttpStatusCode.OK,
            Message = "Menu deleted successfully"
        };
    }        
    #endregion

    #region GetAllMenuAsync
    public async Task<ApiResponse> GetAllMenuAsync(string token, CancellationToken cancellationToken)
    {
        int userId = Int32.Parse(jwtService.GetClaimValue(token, "UserID"));
        (long count, IEnumerable<Menu> menus) = await GetAllAsyncWithCount(
            new Filters<Menu>()
            {
                Filter = x => x.Restaurant.OwnerId == userId && !x.IsDeleted,
                Select = x => new()
                {
                    Id = x.Id,
                    Title = x.Title
                }
            },
            cancellationToken
        );
        IEnumerable<MenuDTO> menuList = MapperlyMapper.Map<Menu, MenuDTO>(menus);

        return new ApiResponse()
        {
            Success = true,
            StatusCode = (int)HttpStatusCode.OK,
            Message = "Menu fetched successfully",
            Data = menuList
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
