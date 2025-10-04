using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Mentori.Infrastructure.Persistence.Seeding
{
    public static class SeedingExtensions
    {
        public static async Task MigrateAndSeedDevAsync(this IHost app, CancellationToken ct = default)
        {
            using var scope = app.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<MentoriDbContext>();

            await db.Database.MigrateAsync(ct);
            await DevSeeder.SeedAsync(db, ct);
        }
    }
}
