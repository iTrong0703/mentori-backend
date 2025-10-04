using Mentori.Domain.Entities;

namespace Mentori.Infrastructure.Repositories
{
    public interface IMentorRepository
    {
        IQueryable<Mentor> Query();
        Task<Mentor?> GetByIdAsync(Guid id, CancellationToken ct = default);
    }
}
