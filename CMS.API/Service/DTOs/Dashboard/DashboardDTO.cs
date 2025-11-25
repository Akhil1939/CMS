namespace CMS.Service.DTOs.Dashboard;

public sealed record DashboardDTO
{
    public long TotalMenuItem { get; set; }
    public long AvailableMenuItems { get; set; }
    public List<TopRatedMenuItemDTO> TopRatedMenuItems { get; set; } = null!;
    public List<BookedTableData> BookedTableDatas { get; set; } = null!;
    public long TotalOrder { get; set; }
    public decimal TotalRevenue { get; set; }
}

public sealed record TopRatedMenuItemDTO
{
    public string Name { get; set; } = string.Empty;
    public decimal AverageRating { get; set; }
}

public sealed record BookedTableData
{
    public string TableName { get; set; } = string.Empty;
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string PhoneNo { get; set; } = string.Empty;
}


