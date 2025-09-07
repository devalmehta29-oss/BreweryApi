using BreweryApi.Entities;
using Microsoft.EntityFrameworkCore;

namespace BreweryApi.Data
{
    public class BreweryDbContext:DbContext
    {
        public BreweryDbContext(DbContextOptions<BreweryDbContext> options)
            : base(options) { }

        public DbSet<Brewery> Breweries { get; set; }
    }
}
