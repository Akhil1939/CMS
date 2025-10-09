using CMS.Common.Constants;
using CMS.Service.Record;

namespace CMS.service.Record;
public record SearchRequestRecord : PageRequestRecord
{
    public string? SortExpression { get; init; }
    public string? SortDirection { get; init; } = Constant.Ascending;
}
