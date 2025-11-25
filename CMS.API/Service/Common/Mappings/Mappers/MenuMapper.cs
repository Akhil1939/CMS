using CMS.Repository.Entities;
using CMS.Service.DTOs.Menu;
using Riok.Mapperly.Abstractions;

namespace Service.Common.Mappings;

public partial class MapperlyMapper
{
    [MapProperty(nameof(Menu.Id), nameof(MenuItemListDTO.MenuId))]
    [MapProperty(nameof(Menu.Title), nameof(MenuItemListDTO.MenuName))]
    [MapProperty(nameof(Menu.MenuItems), nameof(MenuItemListDTO.MenuItems))]
    [MapProperty(nameof(Menu.Description), nameof(MenuItemListDTO.Description))]
    [MapProperty(nameof(Menu.RestaurantId), nameof(MenuItemListDTO.RestaurantId))]
    public static partial MenuItemListDTO MapMenuToMenuItemListDTO(Menu menu);

    [MapProperty(nameof(MenuItem.Id), nameof(MenuItemDTO.MenuItemId))]
    [MapProperty(nameof(MenuItem.MenuId), nameof(MenuItemDTO.MenuId))]
    [MapProperty(nameof(MenuItem.Name), nameof(MenuItemDTO.MenuName))]
    [MapProperty(nameof(MenuItem.Description), nameof(MenuItemDTO.MenuDesc))]
    [MapProperty(nameof(MenuItem.Price), nameof(MenuItemDTO.Price))]
    [MapProperty(nameof(MenuItem.ImageURL), nameof(MenuItemDTO.MenuImgLink))]
    public static partial MenuItemDTO MapMenuItemToMenuItemDTO(MenuItem menuItem);

    public static partial IEnumerable<MenuItemListDTO> MapMenuToMenuItemListDTO(IEnumerable<Menu> menus);

    public static partial IEnumerable<MenuItemDTO> MapMenuItemToMenuItemDTO(IEnumerable<MenuItem> menuItem);

    [MapProperty(nameof(MenuItemListDTO.MenuId), nameof(Menu.Id))]
    [MapProperty(nameof(MenuItemListDTO.MenuName), nameof(Menu.Title))]
    [MapProperty(nameof(MenuItemListDTO.RestaurantId), nameof(Menu.RestaurantId))]
    [MapProperty(nameof(MenuItemListDTO.Description), nameof(Menu.Description))]
    [MapperIgnoreSource(nameof(MenuItemListDTO.MenuItems))]
    public static partial Menu MapMenuItemDTOToMenuItem(MenuItemListDTO dto);



    [MapProperty(nameof(Menu.Id), nameof(MenuDTO.MenuId))]
    [MapProperty(nameof(Menu.Title), nameof(MenuDTO.MenuName))]
    public static partial MenuDTO MapMenuToMenuDTO(Menu menu);
    
    public static partial IEnumerable<MenuDTO> MapMenuToMenuDTO(IEnumerable<Menu> menus);
}
