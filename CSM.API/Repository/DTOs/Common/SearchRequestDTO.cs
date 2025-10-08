using CSM.Common.Constants;

namespace CSM.Repository.DTOs.Common;
public class SearchRequestDTO : PageRequestDTO
{
    public string? SortExpression { get; set; }
    public string? SortDirection { get; set; } = Constant.Ascending;
}
