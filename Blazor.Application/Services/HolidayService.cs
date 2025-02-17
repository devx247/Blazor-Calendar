using System.Net.Http.Json;
using Blazor.Contracts.Models;
using Blazor.Contracts.Services;

namespace Blazor.Application.Services;

public class HolidayService(IHttpClientFactory httpClientFactory) : IHolidayService
{
    private readonly HttpClient _http = httpClientFactory.CreateClient();

    public async Task<List<Holiday>?> GetPublicHolidays(int year, string locale)
    {
        var response = await _http.GetFromJsonAsync<List<Holiday>>($"https://date.nager.at/api/v3/PublicHolidays/{year}/{locale}");
        return response;
    }

    public List<Holiday> GetAustrianHolidays()
    {
        int currentYear = DateTime.Now.Year;

        return new List<Holiday>
        {
            new() { Id = 1, Date = new DateTime(currentYear, 1, 1), LocalName = "Neujahr", CountryCode = "AT" },
            new() { Id = 2, Date = new DateTime(currentYear, 1, 6), LocalName = "Heilige Drei Könige", CountryCode = "AT" },
            new() { Id = 3, Date = new DateTime(currentYear, 4, 1), LocalName = "Ostermontag", CountryCode = "AT" },
            new() { Id = 4, Date = new DateTime(currentYear, 5, 1), LocalName = "Staatsfeiertag", CountryCode = "AT" },
            new() { Id = 5, Date = new DateTime(currentYear, 5, 9), LocalName = "Christi Himmelfahrt", CountryCode = "AT" },
            new() { Id = 6, Date = new DateTime(currentYear, 5, 20), LocalName = "Pfingstmontag", CountryCode = "AT" },
            new() { Id = 7, Date = new DateTime(currentYear, 5, 30), LocalName = "Fronleichnam", CountryCode = "AT" },
            new() { Id = 8, Date = new DateTime(currentYear, 8, 15), LocalName = "Mariä Himmelfahrt", CountryCode = "AT" },
            new() { Id = 9, Date = new DateTime(currentYear, 10, 26), LocalName = "Nationalfeiertag", CountryCode = "AT" },
            new() { Id = 10, Date = new DateTime(currentYear, 11, 1), LocalName = "Allerheiligen", CountryCode = "AT" },
            new() { Id = 11, Date = new DateTime(currentYear, 12, 8), LocalName = "Mariä Empfängnis", CountryCode = "AT" },
            new() { Id = 12, Date = new DateTime(currentYear, 12, 25), LocalName = "Christtag", CountryCode = "AT" },
            new() { Id = 13, Date = new DateTime(currentYear, 12, 26), LocalName = "Stefanitag", CountryCode = "AT" }
        };
    }
}




