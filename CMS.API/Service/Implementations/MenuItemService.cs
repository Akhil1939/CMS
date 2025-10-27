using System.Globalization;
using System.Net;
using CMS.Common.Models;
using CMS.Repository.Criteria;
using CMS.Repository.Entities;
using CMS.Repository.Interfaces;
using CMS.Service.DTOs.Dashboard;
using CMS.Service.DTOs.Menu;
using CMS.Service.Interfaces;
using Service.Common.Mappings;

namespace CMS.Service.Implementations;

public class MenuItemService(IMenuItemRepository repository) : GenericService<MenuItem, MenuItemDTO>(repository), IMenuItemService
{
    #region AddMenuItemAsync
    public async Task<ApiResponse> AddMenuItemAsync(MenuItemDTO dto, CancellationToken cancellationToken)
    {
        bool check = await AnyAsync(x => !x.IsDeleted && x.Name.ToLower().Equals(dto.MenuName.ToLower()), cancellationToken);
        if (check)
        {
            return new ApiResponse()
            {
                Success = false,
                StatusCode = (int)HttpStatusCode.BadRequest,
                Message = "Menu item with same name already exists"
            };
        }
        MenuItem menuItem = MapperlyMapper.Map<MenuItemDTO, MenuItem>(dto);

        if (dto.ImgUrl != null && dto.ImgUrl.Length > 0)
        {
            string uploadFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "MenuItemImages");
            if (!Directory.Exists(uploadFolder)) Directory.CreateDirectory(uploadFolder);
            string fileName = $"{Guid.NewGuid()}_{Path.GetFileName(dto.ImgUrl.FileName)}";
            string filePath = Path.Combine(uploadFolder, fileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await dto.ImgUrl.CopyToAsync(stream, cancellationToken);
            }
            menuItem.ImageURL = fileName;
        }
        menuItem.CreatedDate = DateTime.UtcNow;
        await AddAsync(menuItem, false, cancellationToken);
        return new ApiResponse()
        {
            Success = true,
            StatusCode = (int)HttpStatusCode.OK,
            Message = "Menu item added succesfully"
        };
    }        
    #endregion

    #region DeleteMenuItemsByMenuId
    public async Task DeleteMenuItemsByMenuId(int menuId, CancellationToken cancellationToken)
    {
        await RemoveRangeAsync(
            new Filters<MenuItem>
            {
                Filter = x => x.MenuId == menuId
            },
            cancellationToken
        );
    }   
    #endregion

    #region EditMenuItemAsync
    public async Task<ApiResponse> EditMenuItemAsync(MenuItemDTO dto, CancellationToken cancellationToken)
    {
        bool check = await AnyAsync(x => !x.IsDeleted && x.Name.ToLower().Equals(dto.MenuName.ToLower()) && x.Id != dto.MenuItemId, cancellationToken);
        if (check)
        {
            return new ApiResponse()
            {
                Success = false,
                StatusCode = (int)HttpStatusCode.BadRequest,
                Message = "Menu item with same name already exists"
            };
        }
        MenuItem? item = await GetFirstOrDefaultAsync(dto.MenuItemId, cancellationToken);
        MenuItem menuItem = MapperlyMapper.Map<MenuItemDTO, MenuItem>(dto);
        menuItem.ImageURL = item?.ImageURL;
        if (dto.ImgUrl != null && dto.ImgUrl.Length > 0)
        {
            string uploadFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "MenuItemImages");
            if (!Directory.Exists(uploadFolder)) Directory.CreateDirectory(uploadFolder);
            string fileName = $"{Guid.NewGuid()}_{Path.GetFileName(dto.ImgUrl.FileName)}";
            string filePath = Path.Combine(uploadFolder, fileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await dto.ImgUrl.CopyToAsync(stream, cancellationToken);
            }
            menuItem.ImageURL = fileName;
        }
        menuItem.ModifiedDate = DateTime.UtcNow;
        await UpdateAsync(menuItem, false, cancellationToken);
        return new ApiResponse()
        {
            Success = true,
            StatusCode = (int)HttpStatusCode.OK,
            Message = "Menu item edited succesfully"
        };
    } 
    #endregion

    #region DeleteMenuItemAsync
    public async Task<ApiResponse> DeleteMenuItemAsync(int menuItemId, CancellationToken cancellationToken)
    {
        bool check = await AnyAsync(x => x.Id == menuItemId, cancellationToken);
        if (!check)
        {
            return new ApiResponse()
            {
                Success = false,
                StatusCode = (int)HttpStatusCode.NotFound,
                Message = "Id not present"
            };
        }
        await RemoveAsync(menuItemId, cancellationToken);
        return new ApiResponse()
        {
            Success = true,
            StatusCode = (int)HttpStatusCode.OK,
            Message = "Menu item deleted succesfully"
        };
    }    
    #endregion

    #region GetTotalMenuItem
    public async Task<long> GetTotalMenuItem(int restaurantId, CancellationToken cancellationToken)
    {
        return await GetCountAsync(new Filters<MenuItem>() {
            Filter = x => !x.IsDeleted && x.Menu.RestaurantId == restaurantId
        }, cancellationToken);
    }   
    #endregion

    #region GetAvailableMenuItem
    public async Task<long> GetAvailableMenuItem(int restaurantId, CancellationToken cancellationToken)
    {
        return await GetCountAsync(new Filters<MenuItem>() {
            Filter = x => !x.IsDeleted && x.IsActive && x.Menu.RestaurantId == restaurantId
        }, cancellationToken);
    }   
    #endregion

    #region GetTopRatedMenuItems
    public async Task<List<TopRatedMenuItemDTO>> GetTopRatedMenuItems(int restaurantId, int count, CancellationToken cancellationToken)
    {
        IEnumerable<MenuItem> menuItems = await GetAllAsync(new Filters<MenuItem>()
        {
            PageNumber = 1,
            PageSize = count,
            IsPageRequest = true,
            Filter = x => !x.IsDeleted && x.IsActive && x.Menu.RestaurantId == restaurantId,
            OrderByDescending = [x => x.Rattings.Average(r => r.Score)],
            Select = x => new MenuItem{
                Name = x.Name,
                Rattings = x.Rattings.Select(r => new Rating() {
                    Score = r.Score
                }).ToList()
            }
        }, cancellationToken);
        menuItems = menuItems.ToList();

        List<TopRatedMenuItemDTO> topRatedMenus = menuItems.Select(x => new TopRatedMenuItemDTO(){
            Name = x.Name,
            AverageRating = x.Rattings.Count != 0 ? x.Rattings.Average(r => r.Score) : 0
        }).ToList();

        return topRatedMenus;
    }        
    #endregion

}
