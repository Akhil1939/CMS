using CMS.Repository.DTOs.Common;

namespace CMS.Service.DTOs.Table;

public sealed class TableSearchDTO: PageRequestDTO
{
    public string TableName { get; set; } = string.Empty;
    public string OrderBy { get; set; } = string.Empty;
    public string SortDirection { get; set; } = string.Empty;
}
