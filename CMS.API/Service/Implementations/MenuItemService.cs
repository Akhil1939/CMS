using System.Net;
using CMS.Common.Models;
using CMS.Repository.Criteria;
using CMS.Repository.Entities;
using CMS.Repository.Interfaces;
using CMS.Service.DTOs.Menu;
using CMS.Service.Interfaces;
using Service.Common.Mappings;

namespace CMS.Service.Implementations;

public class MenuItemService(IMenuItemRepository repository, IJwtService jwtService): GenericService<MenuItem, MenuItemDTO>(repository), IMenuItemService
{
    public async Task<ApiResponse> AddMenuItemAsync(MenuItemDTO dto, CancellationToken cancellationToken)
    {
        bool check = await AnyAsync(x => !x.IsDeleted && x.Name.ToLower().Equals(dto.MenuName), cancellationToken);
        if(check)
        {
            return new ApiResponse() {
                Success = false,
                StatusCode = (int)HttpStatusCode.BadRequest,
                Message = "Menu item with same name already exists"
            };
        }
        MenuItem menuItem = MapperlyMapper.Map<MenuItemDTO, MenuItem>(dto);
        await AddAsync(menuItem, false, cancellationToken);
        return new ApiResponse(){
            Success = true,
            StatusCode = (int)HttpStatusCode.OK,
            Message = "Menu item added succesfully"
        };
    }

    public async Task DeleteMenuItemsByMenuId(int menuId, CancellationToken cancellationToken)
    {
        await RemoveRangeAsync(
            new Filters<MenuItem>{
                Filter = x => x.MenuId == menuId
            },
            cancellationToken
        );
    }

    public async Task<ApiResponse> EditMenuItemAsync(MenuItemDTO dto, CancellationToken cancellationToken)
    {
        bool check = await AnyAsync(x => !x.IsDeleted && x.Name.ToLower().Equals(dto.MenuName) && x.Id != dto.MenuItemId, cancellationToken);
        if(check)
        {
            return new ApiResponse() {
                Success = false,
                StatusCode = (int)HttpStatusCode.BadRequest,
                Message = "Menu item with same name already exists"
            };
        }
        MenuItem menuItem = MapperlyMapper.Map<MenuItemDTO, MenuItem>(dto);
        await UpdateAsync(menuItem, false, cancellationToken);
        return new ApiResponse(){
            Success = true,
            StatusCode = (int)HttpStatusCode.OK,
            Message = "Menu item edited succesfully"
        };
    }

    public async Task<ApiResponse> DeleteMenuItemAsync(int menuItemId, CancellationToken cancellationToken)
    {
        await RemoveAsync(menuItemId, cancellationToken);
        return new ApiResponse(){
            Success = true,
            StatusCode = (int)HttpStatusCode.OK,
            Message = "Menu item deleted succesfully"
        };
    }
}
