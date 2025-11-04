using MEdiaSaverEFDemo.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace MEdiaSaverEFDemo.Database;

public class MediaNpgsqlContext : DbContext
{
    public DbSet<Media> Media { get; set; }
    public DbSet<Video> Videos { get; set; }
    public DbSet<MediaTag> Tags { get; set; }
    public DbSet<RecentlyViewed> RecentlyViewedMedia { get; set; }

    public MediaNpgsqlContext() => Database.EnsureCreated();
    public MediaNpgsqlContext(DbContextOptions<MediaNpgsqlContext> options) : base(options)
    {
        Database.EnsureCreated();
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseNpgsql(
            AppSettings.Configuration.GetConnectionString("DefaultConnection"));
        //optionsBuilder.LogTo(Console.WriteLine);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Media>()                // Alternate Key
                    .HasAlternateKey(x => x.MediaPath);
        modelBuilder.Entity<Media>()
                    .Property(x => x.ViewsCount)
                    .HasDefaultValue(0);            // Default Value


        //TODO: Breaks all migrations
//#pragma warning disable CS0618
//        modelBuilder.Entity<Media>()                // Check Constraint
//                    .HasCheckConstraint("ViewsCount", "ViewsCount > 0");            
//#pragma warning restore CS0618 

        modelBuilder.Entity<MediaTag>()             // Unique Constraint
                    .HasIndex(x => x.Name)
                    .IsUnique();
        
        modelBuilder.Entity<RecentlyViewed>()       // Composite Key
                    .HasKey(t => new { t.MediaId, t.TimeOfViewing });

    }
}
