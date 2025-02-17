using Blazor.Application.Common;
using Blazor.Contracts.ViewModels.Base;

namespace Blazor.Application.ViewModels.CalendarEntry;

public class ListViewModel : BaseViewModel
{
	public bool DateSpanWithinDateRange(DateTime? von, DateTime? bis, DateRangeRecord dateRange)
	{
		if (von == null || bis == null) return false;

		return von.Value.Date <= dateRange.Start.Date && bis.Value.Date >= dateRange.End.Date || 
		       DateWithinDateRange(von, dateRange) || // offen von innerhalb selektierter dateRange
		       DateWithinDateRange(bis, dateRange); // offen bis innerhalb selektierter dateRange
	}

	public bool DateWithinDateRange(DateTime? dateTime, DateRangeRecord dateRange)
	{
		if (dateTime == null) return false;
		return dateTime.Value.Date >= dateRange.Start.Date && dateTime.Value.Date <= dateRange.End.Date;
	}
}