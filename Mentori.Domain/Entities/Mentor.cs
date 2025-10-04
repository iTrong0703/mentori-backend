namespace Mentori.Domain.Entities
{
    public class Mentor
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        // 1-1 AppUser
        public Guid AppUserId { get; set; }
        public AppUser AppUser { get; set; } = default!;

        public string Headline { get; set; } = string.Empty;
        public decimal HourlyRate { get; set; }
        public double Rating { get; set; }
        public int Reviews { get; set; }
        public string AvatarUrl { get; set; } = string.Empty;

        // Many-to-many Skills
        public ICollection<Skill> Skills { get; set; } = new List<Skill>();
    }
}
