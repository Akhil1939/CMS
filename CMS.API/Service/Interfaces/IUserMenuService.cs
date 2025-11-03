using CMS.Common.Models;
using CMS.Repository.Entities;
using CMS.Service.DTOs.Menu;

namespace CMS.Service.Interfaces;

public interface IUserMenuService: IGenericService<Menu, MenuItemListDTO>
{
    Task<IEnumerable<MenuItemListDTO>> GetMenuAsync(CancellationToken cancellationToken, int restaurantId = 1);
}
