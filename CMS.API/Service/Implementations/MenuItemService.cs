using System.Data;
using System.Net;
using CMS.Common.Models;
using CMS.Repository.Criteria;
using CMS.Repository.Entities;
using CMS.Repository.Interfaces;
using CMS.Service.DTOs.Dashboard;
using CMS.Service.DTOs.Menu;
using CMS.Service.Interfaces;
using Service.Common.Mappings;
using static CMS.Common.Constants.Constant;

namespace CMS.Service.Implementations;

public class MenuItemService(IMenuItemRepository repository) : GenericService<MenuItem, MenuItemDTO>(repository), IMenuItemService
{
    #region AddMenuItemAsync
    public async Task<ApiResponse> AddMenuItemAsync(MenuItemDTO dto, CancellationToken cancellationToken)
    {
        bool check = await AnyAsync(x => !x.IsDeleted && x.Name.ToLower().Equals(dto.MenuName.ToLower()), cancellationToken);
        if (check)
        {
            throw new DuplicateNameException(ErrorMessages.MenuItemAlreadyExists);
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
            Message = SuccessMessages.MenuItemAddedSuccessfully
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
            throw new DuplicateNameException(ErrorMessages.MenuItemAlreadyExists);
        }
        MenuItem item = await GetFirstOrDefaultAsync(dto.MenuItemId, cancellationToken) ?? throw new NullReferenceException(ErrorMessages.MenuWithIdDoesntExists);
        string fileName = "";
        if (dto.ImgUrl != null && dto.ImgUrl.Length > 0)
        {
            string uploadFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "MenuItemImages");
            if (!Directory.Exists(uploadFolder)) Directory.CreateDirectory(uploadFolder);
            fileName = $"{Guid.NewGuid()}_{Path.GetFileName(dto.ImgUrl.FileName)}";
            string filePath = Path.Combine(uploadFolder, fileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await dto.ImgUrl.CopyToAsync(stream, cancellationToken);
            }
        }
        int id = await UpdateAsync(new Filters<MenuItem>() {
            Filter = x => x.Id == dto.MenuItemId && !x.IsDeleted,
            UpdateExpression = SetPropertyCalls => SetPropertyCalls
                .SetProperty(mi => mi.MenuId, dto.MenuId)
                .SetProperty(mi => mi.Name, dto.MenuName)
                .SetProperty(mi => mi.Description, dto.MenuDesc)
                .SetProperty(mi => mi.Price, dto.Price)
                .SetProperty(mi => mi.ImageURL, dto.ImgUrl != null && dto.ImgUrl.Length > 0 ? fileName : item.ImageURL)
                .SetProperty(mi => mi.ModifiedDate, DateTime.UtcNow)
        }, cancellationToken);
        return new ApiResponse()
        {
            Success = true,
            StatusCode = (int)HttpStatusCode.OK,
            Message = SuccessMessages.MenuItemEditedSuccessfully
        };
    } 
    #endregion

    #region DeleteMenuItemAsync
    public async Task<ApiResponse> DeleteMenuItemAsync(int menuItemId, CancellationToken cancellationToken)
    {
        bool check = await AnyAsync(x => x.Id == menuItemId, cancellationToken);
        if (!check)
        {
            throw new NullReferenceException(ErrorMessages.MenuItemIdNotExists);
        }
        await RemoveAsync(menuItemId, cancellationToken);
        return new ApiResponse()
        {
            Success = true,
            StatusCode = (int)HttpStatusCode.OK,
            Message = SuccessMessages.MenuItemDeletedSuccessfully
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
            Filter = x => !x.IsDeleted && x.IsActive && x.Menu.RestaurantId == restaurantId && x.Rattings.Count != 0,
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
