namespace BreweryApi.Entities
{
    public class Brewery
    {
        public Guid Id { get; set; }
        public string? ApiId { get; set; }
        public string? Name { get; set; }
        public string? City { get; set; }
        public string? Phone { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
    }

}
