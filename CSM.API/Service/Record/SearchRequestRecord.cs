using CSM.Common.Constants;
using CSM.Service.Record;

namespace CSM.service.Record;
public record SearchRequestRecord : PageRequestRecord
{
    public string? SortExpression { get; init; }
    public string? SortDirection { get; init; } = Constant.Ascending;
}
