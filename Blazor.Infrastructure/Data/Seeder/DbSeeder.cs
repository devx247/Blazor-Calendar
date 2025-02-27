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
                new CalendarEntry
                {
                    Description = "Convention: Tech World Expo",
                    Location = locations.First(loc => loc.LocationName == "Main Plaza"),
                    From = DateTime.Now,
                    To = DateTime.Now,
                    LongDescription =
                        "The <b>Tech World Expo</b> is a premier and highly anticipated industry event, bringing together innovators, professionals, and enthusiasts from the cutting-edge worlds of technology and digital transformation. Set at the <b>Main Plaza</b>, a central and iconic venue, the Tech World Expo serves as a congregation for thought leaders, entrepreneurs, and businesses seeking to showcase their latest products, ideas, and breakthroughs.\nThroughout the event, attendees will have the opportunity to explore a myriad of tech-focused exhibits, interactive demonstrations, and keynote presentations from some of the most impactful voices in the global technology landscape. From advancements in Artificial Intelligence, Robotics, Blockchain, and Software Development to next-generation consumer gadgets and smart devices, there’s something for everyone to discover and learn.\nThe event promises not only a wealth of innovation but also interactive workshops, one-on-one networking sessions, and panel discussions packed with insights into the opportunities and challenges of our increasingly connected world. Whether you're a seasoned industry expert or a newcomer passionate about technology, the Tech World Expo sets the stage for making connections and staying ahead of the curve.\nJoin us at the <b>Tech World Expo</b> to be part of the conversation shaping the future of technology. Come prepared to experience innovation at its finest, expand your network, and gain insights that could redefine your professional journey.\n"
                },
                new CalendarEntry
                {
                    Description = "Concert: Jazz Nights",
                    Location = locations.First(loc => loc.LocationName == "Downtown Arena"),
                    From = DateTime.Now,
                    To = DateTime.Now,
                    LongDescription = "Immerse yourself in an unforgettable evening of soulful melodies and captivating rhythms at <b>Jazz Nights</b> hosted at the renowned <b>Downtown Arena</b>. This event is a celebration of the timeless allure of jazz music, featuring a lineup of world-class musicians and local talents who will fill the air with iconic standards, contemporary compositions, and improvisational masterpieces.\nWhether you are a long-time jazz enthusiast or a newcomer to its magic, Jazz Nights promises an experience that’s as inspiring as it is relaxing. The backdrop of the charming Downtown Arena amplifies the ambience, offering a comfortable yet vibrant setting where music lovers can gather, unwind, and appreciate the artistry of live performers.\nFrom smooth saxophone solos to energetic trumpet riffs and a rhythm section that grooves with the heartbeat of the music, this concert will leave you breathless. In between sets, indulge in refreshments from onsite vendors and mingle with other attendees who share your love for live music and the jazzy vibes.\nCome and let your senses be swept away by the artistry, improvisation, and passion of <b>Jazz Nights</b> an evening where music brings people together in perfect harmony.\n"
                },
                new CalendarEntry
                {
                    Description = "Restaurant: Wild Meat Grill",
                    Location = locations.First(loc => loc.LocationName == "Lakeside Pavilion"),
                    From = DateTime.Now,
                    To = DateTime.Now,
                    LongDescription = "Get ready for an extraordinary culinary experience at the <b>Wild Meat Grill</b>, hosted at the serene <b>Lakeside Pavilion</b>. This event is a haven for food enthusiasts seeking to delve into bold and authentic flavors crafted from the finest locally-sourced ingredients.\nAt the <b>Wild Meat Grill</b>, you’ll embark on a gastronomic journey featuring succulent roasted meats, expertly seasoned dishes, and an array of gourmet accompaniments that elevate every bite. The chefs behind the event have meticulously curated a menu where tradition meets innovation—combining time-honored grilling techniques with creative flair to deliver dishes that are nothing short of perfection.\nGuests will enjoy the breathtaking views of the nearby lake, adding a tranquil and picturesque quality to the dining experience. Live cooking stations and interactive culinary demonstrations provide an inside look into the artistry and passion that goes into every dish.\nMore than just a meal, this is an opportunity to connect with fellow food lovers, explore unique flavor profiles, and celebrate the art of grilling in an unforgettable open-air experience at the <b>Wild Meat Grill</b>. Come hungry and ready to savor every moment in this celebration of taste and tradition.\n"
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