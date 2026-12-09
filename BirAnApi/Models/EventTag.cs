namespace BirAnApi.Models
{
    public class EventTag
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public ICollection<EventTagAssignment> EventTagAssignments { get; set; } = new List<EventTagAssignment>();
    }
}