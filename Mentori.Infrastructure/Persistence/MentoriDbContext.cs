using Mentori.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Mentori.Infrastructure.Persistence
{
    public class MentoriDbContext(DbContextOptions options) : DbContext(options)
    {
        public DbSet<AppUser> AppUsers => Set<AppUser>();
        public DbSet<Mentor> Mentors => Set<Mentor>();
        public DbSet<Skill> Skills => Set<Skill>();

        protected override void OnModelCreating(ModelBuilder b)
        {
            base.OnModelCreating(b);

            // AppUser
            b.Entity<AppUser>(e =>
            {
                e.ToTable("AppUsers");
                e.HasKey(x => x.Id);
                e.Property(x => x.DisplayName).HasMaxLength(100).IsRequired();
                e.Property(x => x.Email).HasMaxLength(256).IsRequired();
                e.HasIndex(x => x.Email).IsUnique();
            });

            // Mentor
            b.Entity<Mentor>(e =>
            {
                e.ToTable("Mentors");
                e.HasKey(x => x.Id);
                e.Property(x => x.Headline).HasMaxLength(160);
                e.Property(x => x.HourlyRate).HasColumnType("numeric(10,2)");
                e.HasIndex(x => x.HourlyRate);
                e.HasIndex(x => x.Rating);

                e.HasOne(x => x.AppUser)
                 .WithOne(u => u.MentorProfile!)
                 .HasForeignKey<Mentor>(x => x.AppUserId)
                 .OnDelete(DeleteBehavior.Cascade);

                e.HasMany(x => x.Skills)
                 .WithMany(x => x.Mentors)
                 .UsingEntity(j => j.ToTable("MentorSkills"));
            });

            // Skill
            b.Entity<Skill>(e =>
            {
                e.ToTable("Skills");
                e.HasKey(x => x.Id);
                e.Property(x => x.Name).HasMaxLength(80).IsRequired();
                e.HasIndex(x => x.Name).IsUnique();
            });
        }
    }
}