using CMS.Repository.Entities.Common;

namespace CMS.Repository.Entities;
public sealed class CoverItem : AuditableEntity<int>
{
    public string Name { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public DateTime SyncDate { get; set; } = DateTime.UtcNow;
}
