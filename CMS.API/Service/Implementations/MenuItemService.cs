using System.Data;
using System.Text;
using CMS.Repository.Criteria;
using CMS.Repository.Entities;
using CMS.Repository.Interfaces;
using CMS.Service.DTOs.Dashboard;
using CMS.Service.DTOs.Menu;
using CMS.Service.Interfaces;
using Microsoft.AspNetCore.Hosting;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using Service.Common.Mappings;
using static CMS.Common.Constants.Constant;

namespace CMS.Service.Implementations;

public class MenuItemService(IMenuItemRepository repository, IWebHostEnvironment env, IPdfService pdfService) : GenericService<MenuItem, MenuItemDTO>(repository), IMenuItemService
{
    #region AddMenuItemAsync
    public async Task AddMenuItemAsync(MenuItemDTO dto, CancellationToken cancellationToken)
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
    public async Task EditMenuItemAsync(MenuItemDTO dto, CancellationToken cancellationToken)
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
        int id = await UpdateAsync(new Filters<MenuItem>()
        {
            Filter = x => x.Id == dto.MenuItemId && !x.IsDeleted,
            UpdateExpression = SetPropertyCalls => SetPropertyCalls
                .SetProperty(mi => mi.MenuId, dto.MenuId)
                .SetProperty(mi => mi.Name, dto.MenuName)
                .SetProperty(mi => mi.Description, dto.MenuDesc)
                .SetProperty(mi => mi.Price, dto.Price)
                .SetProperty(mi => mi.IsActive, dto.IsActive)
                .SetProperty(mi => mi.ImageURL, dto.ImgUrl != null && dto.ImgUrl.Length > 0 ? fileName : item.ImageURL)
                .SetProperty(mi => mi.ModifiedDate, DateTime.UtcNow)
        }, cancellationToken);
    }
    #endregion

    #region DeleteMenuItemAsync
    public async Task DeleteMenuItemAsync(int menuItemId, CancellationToken cancellationToken)
    {
        bool check = await AnyAsync(x => x.Id == menuItemId, cancellationToken);
        if (!check)
        {
            throw new NullReferenceException(ErrorMessages.MenuItemIdNotExists);
        }
        check = await AnyAsync(x => x.Id == menuItemId && x.OrderItems.Any(oi => !oi.Order.IsComplete), cancellationToken);
        if (check)
        {
            throw new NullReferenceException("Cannot delete this menu item.");
        }
        await RemoveAsync(menuItemId, cancellationToken);
    }
    #endregion

    #region GetTotalMenuItem
    public async Task<long> GetTotalMenuItem(int restaurantId, CancellationToken cancellationToken)
    {
        return await GetCountAsync(new Filters<MenuItem>()
        {
            Filter = x => !x.IsDeleted && x.Menu.RestaurantId == restaurantId
        }, cancellationToken);
    }
    #endregion

    #region GetAvailableMenuItem
    public async Task<long> GetAvailableMenuItem(int restaurantId, CancellationToken cancellationToken)
    {
        return await GetCountAsync(new Filters<MenuItem>()
        {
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
            Select = x => new MenuItem
            {
                Name = x.Name,
                Rattings = x.Rattings.Select(r => new Rating()
                {
                    Score = r.Score
                }).ToList()
            }
        }, cancellationToken);
        menuItems = menuItems.ToList();

        return menuItems.Select(x => new TopRatedMenuItemDTO()
        { Name = x.Name, AverageRating = x.Rattings.Count != 0 ? x.Rattings.Average(r => r.Score) : 0 }).ToList();
    }
    #endregion

    #region GetAllMenuItems
    public async Task<IEnumerable<MenuItemExcelDTO>> GetAllMenuItems(CancellationToken cancellationToken)
    {
        IEnumerable<MenuItem> menuItems = await GetAllAsync(new Filters<MenuItem>()
        {
            Filter = x => !x.IsDeleted,
            Select = x => new MenuItem
            {
                Id = x.Id,
                MenuId = x.MenuId,
                Name = x.Name,
                Description = x.Description,
                Price = x.Price,
                Menu = new Menu
                {
                    Title = x.Menu.Title
                }
            }
        }, cancellationToken);

        return MapperlyMapper.Map<MenuItem, MenuItemExcelDTO>(menuItems);
    }
    #endregion

    #region ExportMenuItemToExcel
    public async Task<byte[]> ExportMenuItemToExcel(CancellationToken cancellationToken)
    {
        IEnumerable<MenuItemExcelDTO> menuItemDTOs = await GetAllMenuItems(cancellationToken);
        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
        using ExcelPackage package = new();
        ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Menu Items");
        string[] headers = ["Menu Id", "Menu Name", "Name", "Description", "Price"];
        for (int col = 1; col <= headers.Length; col++)
        {
            worksheet.Cells[1, col].Value = headers[col - 1];
            worksheet.Cells[1, col].Style.Fill.PatternType = ExcelFillStyle.Solid;
            worksheet.Cells[1, col].Style.Border.BorderAround(ExcelBorderStyle.Thin);
            worksheet.Cells[1, col].Style.Fill.BackgroundColor.SetColor(System.Drawing.ColorTranslator.FromHtml("#0d6efd"));
            worksheet.Cells[1, col].Style.Font.Bold = true;
        }

        int row = 2;
        foreach (MenuItemExcelDTO mi in menuItemDTOs)
        {
            worksheet.Cells[row, 1].Value = mi.MenuItemId;
            worksheet.Cells[row, 2].Value = mi.MenuName;
            worksheet.Cells[row, 3].Value = mi.MenuItemName;
            worksheet.Cells[row, 4].Value = mi.MenuItemDesc;
            worksheet.Cells[row, 5].Value = mi.Price;

            row++;
        }

        worksheet.Cells[row + 1, 4].Value = "Total Amount - ";
        worksheet.Cells[row + 1, 5].Value = menuItemDTOs.Sum(x => x.Price);
        return package.GetAsByteArray();
    }
    #endregion

    #region ExportMenuItemToPDF
    public async Task<byte[]> ExportMenuItemToPDF(CancellationToken cancellationToken)
    {
        IEnumerable<MenuItemExcelDTO> menuItemDTOs = await GetAllMenuItems(cancellationToken);
        string templatePath = Path.Combine(env.WebRootPath, "pdf-templates", "MenuItemsTemplate.html");
        string htmlTemplate = await File.ReadAllTextAsync(templatePath, cancellationToken);

        StringBuilder rowsBuilder = new();

        foreach (MenuItemExcelDTO m in menuItemDTOs)
        {
            rowsBuilder.Append($@"
            <tr>
                <td>{m.MenuItemId}</td>
                <td>{m.MenuName}</td>
                <td>{m.MenuItemName}</td>
                <td>{m.MenuItemDesc}</td>
                <td>{m.Price}</td>
            </tr>");
        }

        string finalHtml = htmlTemplate.Replace("{{TABLE_ROWS}}", rowsBuilder.ToString());

        return pdfService.GeneratePdf(finalHtml);
    }
    #endregion
}
