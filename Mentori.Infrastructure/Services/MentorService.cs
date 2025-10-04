using Mentori.Application.Abstractions;
using Mentori.Application.DTOs;
using Mentori.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Mentori.Infrastructure.Services
{
    public sealed class MentorService(IMentorRepository repo) : IMentorService
    {
        public async Task<PagedResult<MentorBriefDto>> GetMentorsAsync(
            string? skill, string? domain, decimal? minPrice, decimal? maxPrice,
            int page, int pageSize, string? sort, CancellationToken ct = default)
        {
            var q = repo.Query();

            if (!string.IsNullOrWhiteSpace(skill))
                q = q.Where(m => m.Skills.Any(s => s.Name == skill));

            if (minPrice is not null) q = q.Where(m => m.HourlyRate >= minPrice);
            if (maxPrice is not null) q = q.Where(m => m.HourlyRate <= maxPrice);

            q = sort switch
            {
                "rate_asc" => q.OrderBy(m => m.HourlyRate),
                "rate_desc" => q.OrderByDescending(m => m.HourlyRate),
                "rating_desc" => q.OrderByDescending(m => m.Rating),
                _ => q.OrderByDescending(m => m.Reviews)
            };

            var total = await q.CountAsync(ct);
            var items = await q.Skip((page - 1) * pageSize).Take(pageSize)
                .Select(m => new MentorBriefDto
                {
                    Id = m.Id,
                    FullName = m.AppUser.DisplayName,
                    Headline = m.Headline,
                    Skills = m.Skills.Select(s => s.Name).ToArray(),
                    HourlyRate = m.HourlyRate,
                    Rating = m.Rating,
                    Reviews = m.Reviews,
                    AvatarUrl = m.AvatarUrl
                })
                .ToListAsync(ct);

            return new PagedResult<MentorBriefDto>
            {
                Items = items,
                Total = total,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<MentorBriefDto?> GetMentorByIdAsync(Guid id, CancellationToken ct = default)
        {
            var m = await repo.GetByIdAsync(id, ct);
            return m is null ? null : new MentorBriefDto
            {
                Id = m.Id,
                FullName = m.AppUser.DisplayName,
                Headline = m.Headline,
                Skills = m.Skills.Select(s => s.Name).ToArray(),
                HourlyRate = m.HourlyRate,
                Rating = m.Rating,
                Reviews = m.Reviews,
                AvatarUrl = m.AvatarUrl
            };
        }
    }
}
