
namespace BreweryApi.DTO
{
    public class BreweryDTO
    {
        public string? Name { get; set; }
        public string? City { get; set; }
        public string? Phone { get; set; }
        public Guid Id { get; internal set; }
    }
}
