using System.Text.Json.Serialization;

namespace BirAnApi.Models
{
    public class Category
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string? IconClass { get; set; }

        [JsonIgnore]
        public ICollection<Event> Events { get; set; } = new List<Event>();
    }
}