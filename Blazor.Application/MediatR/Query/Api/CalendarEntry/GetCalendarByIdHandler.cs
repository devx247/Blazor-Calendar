using Blazor.Contracts.Dto;
using Blazor.Contracts.IntegrationEvents;
using Blazor.Contracts.MediatR.Query.Api.CalendarEntry;
using Blazor.Infrastructure.Data;
using MassTransit;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Blazor.Application.MediatR.Query.Api.CalendarEntry;

public sealed record GetCalendarByIdHandler(
    IDbContextFactory<BlazorCalendarDbContext> DbContextFactory,
    IBus Bus,
    ILogger<GetCalendarEntryByIdQuery> Logger) : IRequestHandler<GetCalendarEntryByIdQuery, CalendarEntryDto?>
{
    public async Task<CalendarEntryDto?> Handle(GetCalendarEntryByIdQuery request, CancellationToken cancellationToken)
    {
        CalendarEntryDto? calendarEntryDto = null;

        try
        {
            await using var dbContext = await DbContextFactory.CreateDbContextAsync(cancellationToken);

            var calendarEntry = await dbContext.CalendarEntries
                .Include(c => c.Location)
                .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

            if (calendarEntry != null)
            {
                calendarEntryDto = new CalendarEntryDto
                {
                    Id = calendarEntry.Id,
                    Description = calendarEntry.Description,
                    ShortDescription = calendarEntry.ShortDescription,
                    LongDescription = calendarEntry.LongDescription,
                    From = calendarEntry.From,
                    To = calendarEntry.To,
                    Location = new LocationDto
                    {
                        LocationName = calendarEntry.Location.LocationName,
                        ZipCode = calendarEntry.Location.ZipCode,
                        Street = calendarEntry.Location.Street,
                    },
                };

                await Bus.Publish(new CalendarEntryTopicEvent(calendarEntry.Id, Topics.Regular), cancellationToken);
                await Task.Delay(1000, cancellationToken);
                await Bus.Publish(new CalendarEntryTopicEvent(calendarEntry.Id, Topics.Irregular), cancellationToken);
            }
        }
        catch (Exception e)
        {
            Logger.LogError(e, $"Error disposing DbContext: {e.Message}");
        }

        return calendarEntryDto;
    }
}