using Blazor.Contracts.Models;
using Microsoft.Extensions.Logging;

namespace Blazor.Infrastructure.Data.Seeder;

public class DbSeeder(ILogger<DbSeeder> logger, BlazorCalendarDbContext context)
{
    public async Task SeedAsync()
    {
        try
        {
            //-- Basis / Master Data 
            var locations = new[]
            {
                new Location { LocationName = "Main Plaza" },
                new Location { LocationName = "Downtown Arena" },
                new Location { LocationName = "Lakeside Pavilion" }
            };

            await context.Locations.AddRangeAsync(locations);


            //-- Opening Event (e.g. "Restaurant Wild Meet")
            var openingEvents = new[]
            {
                new CalendarEntry { 
                    Description = "Convention: Tech World Expo", 
                    Location = locations.First(loc => loc.LocationName == "Main Plaza"),
                    From = DateTime.Now,
                    To = DateTime.Now
                },
                new CalendarEntry
                {
                    Description = "Concert: Jazz Nights", 
                    Location = locations.First(loc => loc.LocationName == "Downtown Arena"),
					From = DateTime.Now,
					To = DateTime.Now
				},
                new CalendarEntry
                {
                    Description = "Restaurant: Wild Meat Grill", 
                    Location = locations.First(loc => loc.LocationName == "Lakeside Pavilion"),
					From = DateTime.Now,
					To = DateTime.Now
				}
            };
            await context.CalendarEntries.AddRangeAsync(openingEvents);
			
            await context.SaveChangesAsync();
        }
        catch (Exception e)
        {
            logger.LogError(e, "Error while seeding database: {error}", e.Message);
        }
    }
}