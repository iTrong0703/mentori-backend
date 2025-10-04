using Mentori.Domain.Entities;
using Mentori.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Mentori.Infrastructure.Repositories
{
    public sealed class EfMentorRepository(MentoriDbContext db) : IMentorRepository
    {
        public IQueryable<Mentor> Query()
            => db.Mentors
                 .AsNoTracking()
                 .Include(m => m.Skills)            // many-to-many
                 .Include(m => m.AppUser);

        public Task<Mentor?> GetByIdAsync(Guid id, CancellationToken ct = default)
            => db.Mentors.AsNoTracking()
                .Include(m => m.Skills)
                .Include(m => m.AppUser)
                .FirstOrDefaultAsync(m => m.Id == id, ct);
    }
}
