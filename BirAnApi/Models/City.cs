namespace BirAnApi.Models
{
    public class City
    {
        public int Id { get; set; }
        public string CityName { get; set; } = string.Empty;
        public int PlateCode { get; set; }

        public ICollection<Venue> Venues { get; set; } = new List<Venue>();
    }
}
