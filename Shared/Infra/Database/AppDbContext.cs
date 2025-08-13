using Microsoft.EntityFrameworkCore;
using PodcastSaaS.Api.Modules.Users.Domain;

namespace PodcastSaaS.Api.Shared.Infra.Database
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users => Set<User>();

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options){}

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasPostgresExtension("uuid-ossp");

            modelBuilder.Entity<User>(e =>
            {
                e.ToTable("users");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("id");
                e.Property(x => x.Login).HasColumnName("login");
                e.HasIndex(x => x.Login).IsUnique();
                e.Property(x => x.Password).HasColumnName("password");
                e.Property(x => x.Name).HasColumnName("name");
                e.Property(x => x.Role).HasColumnName("role");
                e.Property(x => x.CreatedAt).HasColumnName("created_at");
                e.Property(x => x.UpdatedAt).HasColumnName("updated_at");
            });
        }
    }
}
