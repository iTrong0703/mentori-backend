namespace Mentori.Domain.Entities
{
    public class AppUser
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public required string DisplayName { get; set; }
        public required string Email { get; set; }


        // Navigation property
        public Mentor? MentorProfile { get; set; }
    }
}
