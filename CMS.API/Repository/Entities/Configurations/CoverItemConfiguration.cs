using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CMS.Repository.Entities.Configurations;
public class CoverItemConfiguration : IEntityTypeConfiguration<CoverItem>
{
    public void Configure(EntityTypeBuilder<CoverItem> builder)
    {
        builder.Property(x => x.Name).HasMaxLength(20);
        builder.HasData(
                new CoverItem
                {
                    Id = 1,
                    Name = "Book",
                    CreatedBy = 1,
                    CreatedDate = new DateTime(2025, 8, 28, 12, 0, 0, DateTimeKind.Utc),
                    SyncDate = new DateTime(2025, 8, 28, 12, 0, 0, DateTimeKind.Utc),
                    Url = "https://example.com/book"
                },
                new CoverItem
                {
                    Id = 2,
                    Name = "Magazine",
                    CreatedBy = 1,
                    CreatedDate = new DateTime(2025, 8, 28, 12, 0, 0, DateTimeKind.Utc),
                    SyncDate = new DateTime(2025, 8, 28, 12, 0, 0, DateTimeKind.Utc),
                    Url = "https://example.com/magazine"
                },
                new CoverItem
                {
                    Id = 3,
                    Name = "Notebook",
                    CreatedBy = 1,
                    CreatedDate = new DateTime(2025, 8, 28, 12, 0, 0, DateTimeKind.Utc),
                    SyncDate = new DateTime(2025, 8, 28, 12, 0, 0, DateTimeKind.Utc),
                    Url = "https://example.com/notebook"
                }
            );
    }
}
