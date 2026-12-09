namespace BirAnApi.DTOs
{
    public class EventCreateDto
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Location { get; set; }
        public DateTime EventDate { get; set; }
        public int Capacity { get; set; }
        public string? ImageUrl { get; set; }
        public int CategoryId { get; set; }
        public int? VenueId { get; set; }
    }

    public class RegistrationCreateDto
    {
        public int EventId { get; set; }
        public int UserId { get; set; }
    }

    public class ReviewCreateDto
    {
        public int EventId { get; set; }
        public int UserId { get; set; }
        public int Rating { get; set; }
        public string? Comment { get; set; }
    }
}