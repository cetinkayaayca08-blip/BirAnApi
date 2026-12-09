namespace BirAnApi.Models
{
    public class TicketType
    {
        public int Id { get; set; }
        public int EventId { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Quota { get; set; }

        public Event? Event { get; set; }
    }
}
