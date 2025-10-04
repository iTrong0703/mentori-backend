namespace Mentori.Domain.Entities
{
    public class Skill
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!; // unique

        public ICollection<Mentor> Mentors { get; set; } = new List<Mentor>();
    }
}
