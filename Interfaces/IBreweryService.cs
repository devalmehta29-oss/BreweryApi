using BreweryApi.DTO;
namespace BreweryApi.Interfaces
{
    public interface IBreweryService
    {
        Task<List<BreweryDTO>> GetBreweriesAsync(string? search = null, string? sortBy = null, double? userLat = null, double? userLon = null, bool? autocomplete = null, int limit = 5);
    }
}
