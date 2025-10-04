namespace Mentori.Application.DTOs
{
    public sealed class MentorBriefDto
    {
        public Guid Id { get; init; }
        public string FullName { get; init; } = default!;
        public string Headline { get; init; } = default!;
        public string[] Skills { get; init; } = Array.Empty<string>();
        public decimal HourlyRate { get; init; }
        public double Rating { get; init; }
        public int Reviews { get; init; }
        public string AvatarUrl { get; init; } = default!;
    }

    public sealed class PagedResult<T>
    {
        public required IReadOnlyList<T> Items { get; init; }
        public required int Total { get; init; }
        public required int Page { get; init; }
        public required int PageSize { get; init; }
    }
}
