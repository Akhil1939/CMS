namespace CMS.Service.DTOs.CoverItem;
public sealed class CoverItemDTO
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public DateTime SyncDate { get; set; } = DateTime.UtcNow;

}
