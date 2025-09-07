using BreweryApi.Data;
using BreweryApi.DTO;
using BreweryApi.Helpers;
using BreweryApi.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace BreweryApi.Services
{
    public class BreweryService : IBreweryService
    {
        private readonly BreweryDbContext _db;
        private readonly IMemoryCache _cache;
        private readonly ILogger<BreweryService> _logger;

        private const string CacheKeyPrefix = "breweries_cache_";

        public BreweryService(BreweryDbContext db, IMemoryCache cache, ILogger<BreweryService> logger)
        {
            _db = db;
            _cache = cache;
            _logger = logger;
        }

        public async Task<List<BreweryDTO>> GetBreweriesAsync(string? search = null, string? sortBy = null, double? userLat = null, double? userLon = null, bool? autocomplete = false, int limit = 5)
        {
            var cacheKey = $"{CacheKeyPrefix}{search ?? "all"}_{sortBy}_{userLat}_{userLon}";

            try
            {
                _logger.LogInformation($"Fetching breweries: search={search}, sortBy={sortBy}, userLat={userLat}, userLon={userLon}, autocomplete={autocomplete}, limit={limit}");

                if (_cache.TryGetValue(cacheKey, out List<BreweryDTO>? cachedBreweries))
                {
                    _logger.LogInformation("Cache hit for key {CacheKey}", cacheKey);
                    return cachedBreweries;
                }

                var query = _db.Breweries.AsQueryable();

                if (!string.IsNullOrWhiteSpace(search))
                {
                    query = query.Where(b =>
                                            b.Name!.ToLower().Contains(search.ToLower()) ||
                                            b.City!.ToLower().Contains(search.ToLower()));
                    _logger.LogInformation($"Applied search filter: {search}");
                }
                List<BreweryDTO>? autocompleteResult = null;
                if (autocomplete == true)
                {
                    autocompleteResult = await query
                        .OrderBy(b => b.Name)
                        .Take(limit)
                        .Select(b => new BreweryDTO
                        {
                            Id = b.Id,
                            Name = b.Name!,
                            City = b.City!,
                            Phone = b.Phone
                        })
                        .ToListAsync();
                    _logger.LogInformation($"Autocomplete result returned {autocompleteResult.Count} breweries.");
                }
                var breweries = await query.ToListAsync();
                _logger.LogInformation($"Fetched {breweries.Count} breweries from DB.");

                switch (sortBy?.ToLower())
                {
                    case "name":
                        breweries = breweries.OrderBy(b => b.Name).ToList();
                        break;

                    case "city":
                        breweries = breweries.OrderBy(b => b.City).ToList();
                        break;

                    case "distance" when userLat.HasValue && userLon.HasValue:
                        breweries = breweries
                            .OrderBy(b => DistanceCalculator.CalculateDistance(userLat.Value, userLon.Value, b.Latitude, b.Longitude))
                            .ToList();
                        break;

                    default:
                        break;
                }

                var breweryDtos = breweries.Select(b => new BreweryDTO
                {
                    Id = b.Id,
                    Name = b.Name!,
                    City = b.City!,
                    Phone = b.Phone
                }).ToList();

                _cache.Set(cacheKey, breweryDtos, new MemoryCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10)
                });

                _logger.LogInformation($"Cached {breweryDtos.Count} breweries under key {cacheKey}.");

                return breweryDtos;
            }
            catch(Exception e)
            {
                _logger.LogError(e, "Unexpected error in GetBreweriesAsync.");
                throw;
            }
        }

    }
}
