using Mentori.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Mentori.Infrastructure.Persistence.Seeding
{
    internal static class DevSeeder
    {
        public static async Task SeedAsync(MentoriDbContext db, CancellationToken ct = default)
        {
            // Đã có dữ liệu thì bỏ qua (idempotent)
            if (await db.AppUsers.AnyAsync(ct)) return;

            var u1 = new AppUser { DisplayName = "Lê Minh", Email = "minh@example.com" };
            var u2 = new AppUser { DisplayName = "Trần An", Email = "an@example.com" };

            var s1 = new Skill { Name = "csharp" };
            var s2 = new Skill { Name = ".net" };
            var s3 = new Skill { Name = "sql" };

            var m1 = new Mentor
            {
                AppUser = u1,
                Headline = "Senior .NET Dev",
                HourlyRate = 20,
                Rating = 4.8,
                Reviews = 35,
                AvatarUrl = ""
            };
            m1.Skills.Add(s1); m1.Skills.Add(s2); m1.Skills.Add(s3);

            var m2 = new Mentor
            {
                AppUser = u2,
                Headline = "Backend Engineer",
                HourlyRate = 15,
                Rating = 4.5,
                Reviews = 18,
                AvatarUrl = ""
            };
            m2.Skills.Add(s3);

            db.AddRange(m1, m2);
            await db.SaveChangesAsync(ct);
        }
    }
}
