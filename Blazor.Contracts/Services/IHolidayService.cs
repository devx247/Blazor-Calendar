using Blazor.Contracts.Models;


namespace Blazor.Contracts.Services;

public interface IHolidayService
{
	List<Holiday> GetAustrianHolidays();
	Task<List<Holiday>?> GetPublicHolidays(int year, string locale);
}