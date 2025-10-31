using System.Data;
using CMS.Repository.Criteria;
using CMS.Repository.Entities;
using CMS.Repository.Interfaces;
using CMS.Service.DTOs.Menu;
using CMS.Service.Interfaces;
using Microsoft.AspNetCore.Http;
using Service.Common.Mappings;
using static CMS.Common.Constants.Constant;

namespace CMS.Service.Implementations;

public class MenuService(IMenuRepository repository, IJwtService jwtService, IMenuItemService menuItemService, IHttpContextAccessor httpContextAccessor) : GenericService<Menu, MenuItemListDTO>(repository), IMenuService
{
    #region GetMenuAsync
    public async Task<IEnumerable<MenuItemListDTO>> GetMenuAsync(string token, CancellationToken cancellationToken)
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
        return MapperlyMapper.Map<Menu, MenuItemListDTO>(menus);
    }
    #endregion

    #region AddMenuAsync
    public async Task AddMenuAsync(MenuItemListDTO dto, CancellationToken cancellationToken)
    {
        bool check = await AnyAsync(x => x.Title.ToLower().Equals(dto.MenuName.ToLower()) && !x.IsDeleted, cancellationToken);
        if (check)
        {
            throw new DuplicateNameException(ErrorMessages.MenuWithThisNameExists);
        }
        Menu menu = MapperlyMapper.Map<MenuItemListDTO, Menu>(dto);
        menu.CreatedDate = DateTime.UtcNow;
        await AddAsync(menu, false, cancellationToken);
    }
    #endregion

    #region EditMenuAsync
    public async Task EditMenuAsync(MenuItemListDTO dto, CancellationToken cancellationToken)
    {
        bool check = await AnyAsync(x => x.Title.ToLower().Equals(dto.MenuName.ToLower()) && !x.IsDeleted && x.Id != dto.MenuId, cancellationToken);
        if (check)
        {
            throw new DuplicateNameException(ErrorMessages.MenuWithThisNameExists);
        }
        int id = await UpdateAsync(new Filters<Menu>()
        {
            Filter = x => x.Id == dto.MenuId && !x.IsDeleted,
            UpdateExpression = SetPropertyCalls => SetPropertyCalls
                .SetProperty(m => m.Title, dto.MenuName)
                .SetProperty(m => m.Description, dto.Description)
                .SetProperty(m => m.RestaurantId, dto.RestaurantId)
                .SetProperty(m => m.ModifiedDate, DateTime.UtcNow)
        }, cancellationToken);
    }
    #endregion

    #region ChangeMenuActive
    public async Task<bool> ChangeMenuActive(int menuId, CancellationToken cancellationToken)
    {
        Menu menu = await GetFirstOrDefaultAsync(menuId, cancellationToken) ?? throw new NullReferenceException(ErrorMessages.MenuWithIdDoesntExists);
        await UpdateAsync(new Filters<Menu>() {
            Filter = x => x.Id == menuId,
            UpdateExpression = SetPropertyCalls => SetPropertyCalls
                .SetProperty(m => m.IsActive, !menu.IsActive)
        }, cancellationToken);
        return menu.IsActive;
    }
    #endregion

    #region DeleteMenuAsync
    public async Task DeleteMenuAsync(int menuId, CancellationToken cancellationToken)
    {
        bool check = await AnyAsync(x => x.Id == menuId, cancellationToken);
        if (!check)
        {
            throw new NullReferenceException(ErrorMessages.MenuWithIdDoesntExists);
        }
        check = await AnyAsync(x => x.Id == menuId && x.MenuItems.Any(mi => mi.OrderItems.Any(oi => !oi.Order.IsComplete)), cancellationToken);
        if(check) {
            throw new NullReferenceException("Cannot delete this menu.");
        }
        await menuItemService.DeleteMenuItemsByMenuId(menuId, cancellationToken);
        await RemoveAsync(menuId, cancellationToken);
    }
    #endregion

    #region GetAllMenuAsync
    public async Task<IEnumerable<MenuDTO>> GetAllMenuAsync(string token, CancellationToken cancellationToken)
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
        return MapperlyMapper.Map<Menu, MenuDTO>(menus);
    }
    #endregion

    private static string GenerateImageUrl(string? imageFileName, IHttpContextAccessor httpContext)
    {
        if (string.IsNullOrEmpty(imageFileName))
            return $"/MenuItemImages/defaultMenuItem.jfif";

        return $"/MenuItemImages/{imageFileName}";
    }
}
