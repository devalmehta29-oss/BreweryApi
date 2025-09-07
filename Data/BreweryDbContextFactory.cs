using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace BreweryApi.Data
{
    public class BreweryDbContextFactory : IDesignTimeDbContextFactory<BreweryDbContext>
    {
        public BreweryDbContext CreateDbContext(string[] args)
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            var optionsBuilder = new DbContextOptionsBuilder<BreweryDbContext>();
            optionsBuilder.UseSqlite(configuration.GetConnectionString("DefaultConnection")); 

            return new BreweryDbContext(optionsBuilder.Options);
        }
    }
}
