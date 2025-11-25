using CMS.Repository.Entities;
using CMS.Service.DTOs.Dashboard;
using CMS.Service.DTOs.Menu;

namespace CMS.Service.Interfaces;

public interface IMenuItemService: IGenericService<MenuItem, MenuItemDTO>
{
    Task AddMenuItemAsync(MenuItemDTO dto, CancellationToken cancellationToken);
    Task DeleteMenuItemsByMenuId(int menuId, CancellationToken cancellationToken);
    Task EditMenuItemAsync(MenuItemDTO dto, CancellationToken cancellationToken);
    Task DeleteMenuItemAsync(int menuItemId, CancellationToken cancellationToken);
    Task<long> GetTotalMenuItem(int restaurantId, CancellationToken cancellationToken);
    Task<long> GetAvailableMenuItem(int restaurantId, CancellationToken cancellationToken);
    Task<List<TopRatedMenuItemDTO>> GetTopRatedMenuItems(int restaurantId, int count, CancellationToken cancellationToken);
    Task<IEnumerable<MenuItemExcelDTO>> GetAllMenuItems(CancellationToken cancellationToken);
    Task<byte[]> ExportMenuItemToExcel(CancellationToken cancellationToken);
    Task<byte[]> ExportMenuItemToPDF(CancellationToken cancellationToken);
}
