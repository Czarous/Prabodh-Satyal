using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace Prabodh_Satyal.Data
{
    public class AppDbContext : IdentityDbContext<IdentityUser>
    {
        public DbSet<FacebookPost> FacebookPosts { get; set; }
        public DbSet<LinkedInPost> LinkedInPosts { get; set; }
        public DbSet<AdminUser> UserAdmins { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure FacebookPost
            modelBuilder.Entity<FacebookPost>()
                .Property(p => p.PostUrl)
                .HasMaxLength(2000)
                .IsRequired();

            modelBuilder.Entity<FacebookPost>()
                .Property(p => p.PostedOn)
                .HasDefaultValueSql("GETUTCDATE()");

            // Configure LinkedInPost
            modelBuilder.Entity<LinkedInPost>()
                .Property(p => p.PostUrl)
                .HasMaxLength(2000)
                .IsRequired();

            modelBuilder.Entity<LinkedInPost>()
                .Property(p => p.PostedOn)
                .HasDefaultValueSql("GETUTCDATE()");

            // Configure AdminUser
            modelBuilder.Entity<AdminUser>()
                .Property(a => a.Username)
                .HasMaxLength(100)
                .IsRequired();

            modelBuilder.Entity<AdminUser>()
                .HasIndex(a => a.Username)
                .IsUnique();

            modelBuilder.Entity<AdminUser>()
                .HasOne(a => a.IdentityUser)
                .WithOne()
                .HasForeignKey<AdminUser>(a => a.IdentityUserId);
        }
    }
}