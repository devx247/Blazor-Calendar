using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Blazor.Infrastructure.Data
{
	public class BlazorCalendarEntryDbContextFactory : IDesignTimeDbContextFactory<BlazorCalendarDbContext>
	{
		public BlazorCalendarDbContext CreateDbContext(string[] args)
		{
			var currentDir = AppContext.BaseDirectory;
			System.Diagnostics.Debug.WriteLine($"currentDir: {currentDir}");
			
			// Build configuration
			var configuration = new ConfigurationBuilder()
				.SetBasePath(currentDir) // Optional if you want to specify the base path
				.AddJsonFile("appsettings.json")
				.AddJsonFile("appsettings.Development.json", optional: true)
				.Build();
			// Configure DbContextOptions
			var optionsBuilder = new DbContextOptionsBuilder<BlazorCalendarDbContext>();
			optionsBuilder.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
			return new BlazorCalendarDbContext(optionsBuilder.Options);
		}
	}
}