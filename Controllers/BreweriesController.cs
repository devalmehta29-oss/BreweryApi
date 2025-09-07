using BreweryApi.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BreweryApi.Controllers
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    //[Authorize(Roles ="Admin")]
    public class BreweriesController : Controller
    {
        private readonly IBreweryService _breweryService;
        private readonly ILogger<BreweriesController> _logger;

        public BreweriesController(IBreweryService breweryService, ILogger<BreweriesController> logger)
        {
            _breweryService = breweryService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Get(
        [FromQuery] string? search,
        [FromQuery] string? sortBy,
        [FromQuery] double? lat,
        [FromQuery] double? lon,
        [FromQuery] bool? autocomplete,
        [FromQuery] int limit)
        {
            try
            {
                _logger.LogInformation($"Fetching breweries with parameters: search={search}, sortBy={sortBy}, lat={lat}, lon={lon}, autocomplete={autocomplete}, limit={limit}");
                var result = await _breweryService.GetBreweriesAsync(search, sortBy, lat, lon, autocomplete, limit);

                _logger.LogInformation($"Successfully fetched {result.Count} breweries.");

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred while fetching breweries.");
                return StatusCode(500, new { Message = "An unexpected error occurred. Please try again later." });
            }
        }
    }
}
