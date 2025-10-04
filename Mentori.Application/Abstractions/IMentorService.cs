using Mentori.Application.DTOs;

namespace Mentori.Application.Abstractions
{
    public interface IMentorService
    {
        Task<PagedResult<MentorBriefDto>> GetMentorsAsync(
            string? skill, string? domain, decimal? minPrice, decimal? maxPrice,
            int page, int pageSize, string? sort, CancellationToken ct = default);

        Task<MentorBriefDto?> GetMentorByIdAsync(Guid id, CancellationToken ct = default);
    }
}
