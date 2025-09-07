using BreweryApi.Data;
using BreweryApi.DTO;
using BreweryApi.Entities;
using Microsoft.EntityFrameworkCore;

namespace BreweryApi.Services
{
    public class BreweryRefreshService : BackgroundService
    {
        private readonly ILogger<BreweryRefreshService> _logger;
        private readonly IHttpClientFactory _clientFactory;
        private readonly IDbContextFactory<BreweryDbContext> _dbFactory;

        private const string ApiBaseUrl = "https://api.openbrewerydb.org/v1/breweries";
        private const int PageSize = 50;

        public BreweryRefreshService(ILogger<BreweryRefreshService> logger, IHttpClientFactory clientFactory, IDbContextFactory<BreweryDbContext> dbFactory)
        {
            _logger = logger;
            _clientFactory = clientFactory;
            _dbFactory = dbFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("BreweryRefreshService started at {Time}", DateTime.Now);

            while (!stoppingToken.IsCancellationRequested)
            {
                int page = 1;
                bool moreData = true;

                try
                {
                    while (moreData && !stoppingToken.IsCancellationRequested)
                    {
                        var client = _clientFactory.CreateClient();
                        client.Timeout = TimeSpan.FromMinutes(5);

                        var url = $"{ApiBaseUrl}?page={page}&per_page={PageSize}";
                        _logger.LogInformation("Fetching page {Page} from API...", page);

                        List<BreweryApiDto>? batchDtos = null;
                        try
                        {
                            batchDtos = await client.GetFromJsonAsync<List<BreweryApiDto>>(url, stoppingToken);
                        }
                        catch (TaskCanceledException)
                        {
                            _logger.LogInformation("Task cancelled while fetching page {Page}, likely due to stopping token.", page);
                            break;
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "Error fetching page {Page} from API", page);
                            break;
                        }

                        if (batchDtos == null || batchDtos.Count == 0)
                        {
                            moreData = false;
                            _logger.LogInformation("No more breweries returned by API. Finished fetching.");
                            break;
                        }

                        var mappedBatch = batchDtos.Select(b => new Brewery
                        {
                            ApiId = b.id,
                            Name = b.name,
                            City = b.city,
                            Phone = b.phone,
                            Latitude = double.TryParse(b.latitude, out var lat) ? lat : (double?)null,
                            Longitude = double.TryParse(b.longitude, out var lon) ? lon : (double?)null
                        }).ToList();

                        try
                        {
                            await using var db = await _dbFactory.CreateDbContextAsync(stoppingToken);
                            db.Breweries.AddRange(mappedBatch);
                            await db.SaveChangesAsync(stoppingToken);
                            _logger.LogInformation("Inserted {Count} breweries from page {Page}", mappedBatch.Count, page);
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "Error inserting breweries for page {Page}", page);
                        }

                        page++;
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Unexpected error during brewery refresh.");
                }

                try
                {
                    _logger.LogInformation("Waiting 10 minutes before next refresh...");
                    await Task.Delay(TimeSpan.FromMinutes(10), stoppingToken);
                }
                catch (Exception e)
                {
                    _logger.LogError(e,"BreweryRefreshService stopping during delay.");
                    break;
                }
            }

            _logger.LogInformation("BreweryRefreshService has stopped.");
        }
    }
}
