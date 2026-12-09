namespace BirAnApi.Models
{
    public class Venue
    {
        public int Id { get; set; }
        public string VenueName { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public int Capacity { get; set; }

        public int CityId { get; set; }
        public City City { get; set; } = null!;

        public ICollection<Event> Events { get; set; } = new List<Event>();
    }
}