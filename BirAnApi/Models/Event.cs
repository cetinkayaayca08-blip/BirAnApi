using System.Text.Json.Serialization;

namespace BirAnApi.Models
{
    public class Event
    {
        public int EventId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public DateTime EventDate { get; set; }
        public int Capacity { get; set; }
        public int CurrentParticipants { get; set; }
        public string? ImageUrl { get; set; }

        public int CategoryId { get; set; }
        
        [JsonIgnore]
        public Category? Category { get; set; }
    }
}