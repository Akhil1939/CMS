using CMS.Repository.Entities;
using Microsoft.EntityFrameworkCore;

namespace CMS.Repository.Contexts;
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    #region DBSet
    public virtual DbSet<Role> Roles { get; set; }
    public virtual DbSet<User> Users { get; set; }
    public virtual DbSet<Restaurant> Restaurants { get; set; }
    public virtual DbSet<Menu> Menus { get; set; }
    public virtual DbSet<MenuItem> MenuItems { get; set; }
    public virtual DbSet<Rating> Rattings { get; set; }
    public virtual DbSet<Table> Tables { get; set; }
    public virtual DbSet<BookedTable> BookedTables { get; set; }
    public virtual DbSet<Order> Orders { get; set; }
    public virtual DbSet<OrderItem> OrderItems { get; set; }
    public virtual DbSet<CustomerOrder> CustomerOrders { get; set; }
    #endregion

    #region Methods
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Role>(entity => {
            entity.HasKey(e => e.Id);
        });

        modelBuilder.Entity<User>(entity => {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.CreatedDate).HasDefaultValueSql("now()");
        });

        modelBuilder.Entity<Restaurant>(entity => {
            entity.HasKey(e =>e.Id);
            entity.Property(e => e.CreatedDate).HasDefaultValueSql("now()");
            entity.HasOne(r => r.Owner).WithOne(u => u.Restaurant).HasForeignKey<Restaurant>(r => r.OwnerId).IsRequired().OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Menu>(entity => {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.CreatedDate).HasDefaultValueSql("now()");
        });

        modelBuilder.Entity<MenuItem>(entity => {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.CreatedDate).HasDefaultValueSql("now()");
        });

        modelBuilder.Entity<Rating>(entity => {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.CreatedDate).HasDefaultValueSql("now()");
        });

        modelBuilder.Entity<Table>(entity => {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.CreatedDate).HasDefaultValueSql("now()");
        });

        modelBuilder.Entity<BookedTable>(entity => {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.CreatedDate).HasDefaultValueSql("now()");
            entity.HasOne(e => e.Table)
                .WithMany(t => t.BookedTables)
                .HasForeignKey(e => e.TableId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<Order>(entity => {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.CreatedDate).HasDefaultValueSql("now()");
            entity.Property(e => e.IsComplete).HasDefaultValue(false);
            entity.HasOne(e => e.Table)
                .WithMany(t => t.Orders)
                .HasForeignKey(e => e.TableId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<OrderItem>(entity => {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.CreatedDate).HasDefaultValueSql("now()");
        });

        modelBuilder.Entity<CustomerOrder>(entity => {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.CreatedDate).HasDefaultValueSql("now()");
            entity.Property(e => e.IsApplied).HasDefaultValue(false);
        });

        base.OnModelCreating(modelBuilder);
    }

    #endregion
}
