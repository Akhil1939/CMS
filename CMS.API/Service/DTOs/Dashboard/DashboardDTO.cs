namespace CMS.Service.DTOs.Dashboard;

public class DashboardDTO
{
    public long TotalMenuItem { get; set; }
    public long AvailableMenuItems { get; set; }
    public List<TopRatedMenuItemDTO> TopRatedMenuItems { get; set; } = null!;
}

public class TopRatedMenuItemDTO
{
    public string Name { get; set; } = string.Empty;
    public decimal AverageRating { get; set; }
}


