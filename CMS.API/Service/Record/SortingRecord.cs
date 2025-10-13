using CMS.Common.Constants;

namespace CMS.Service.Record;
public record SortingRecord
{
    public string? SortExpression { get; init; }
    public string? SortDirection { get; init; } = Constant.Ascending;
}
