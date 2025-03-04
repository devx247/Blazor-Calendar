using Blazor.Contracts.Models;
using Microsoft.EntityFrameworkCore;

// ReSharper disable once CheckNamespace  - do not change
namespace Blazor.Infrastructure.Data;

public partial class BlazorCalendarDbContext
{
    private static readonly Func<BlazorCalendarDbContext, IEnumerable<CalendarEntry>> QueryGetCalendarEntries =
        EF.CompileQuery((BlazorCalendarDbContext context) =>
            context.CalendarEntries
                .Include(v => v.Location)
                .AsSplitQuery()
                .Where(v => v.Deleted == null || !v.Deleted.Value)
        );

    public IEnumerable<CalendarEntry> GetCalendarEntries() => QueryGetCalendarEntries(this);
}