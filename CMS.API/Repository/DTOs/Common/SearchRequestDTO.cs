using CMS.Common.Constants;

namespace CMS.Repository.DTOs.Common;
public class SearchRequestDTO : PageRequestDTO
{
    public string? SortExpression { get; set; }
    public string? SortDirection { get; set; } = Constant.Ascending;
}
