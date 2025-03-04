using Blazor.Contracts.Dto;
using Blazor.Contracts.Events;
using Blazor.Contracts.MediatR.Command.Api.CalendarEntry;
using Blazor.Contracts.Models;
using Blazor.Infrastructure.Data;
using MassTransit;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Blazor.Application.MediatR.Command.Api.CalendarEntry;

public sealed record CreateCalendarEntryHandler(
    IDbContextFactory<BlazorCalendarDbContext> DbContextFactory,
    IPublishEndpoint PublishEndpoint,
    ILogger<CreateCalendarEntryHandler> Logger)
    : IRequestHandler<CreateCalendarEntryCommand, Contracts.Models.CalendarEntry>
{
    public async Task<Contracts.Models.CalendarEntry> Handle(CreateCalendarEntryCommand request,
        CancellationToken cancellationToken)
    {
        Contracts.Models.CalendarEntry calendarEntry = new()
        {
            Title = request.CalendarEntryDto.Title,
            Description = request.CalendarEntryDto.Description,
            ShortDescription = request.CalendarEntryDto.ShortDescription,
            LongDescription = request.CalendarEntryDto.LongDescription,
            From = request.CalendarEntryDto.From,
            To = request.CalendarEntryDto.To,
        };

        try
        {
            await using var dbContext = await DbContextFactory.CreateDbContextAsync(cancellationToken);

            calendarEntry = dbContext.Add(calendarEntry).Entity;
            await dbContext.SaveChangesAsync(cancellationToken);
            
            await PublishEndpoint.Publish(new CalendarEntryCreatedEvent(calendarEntry.Id), cancellationToken);
        }
        catch (Exception e)
        {
            Logger.LogError(e, $"Error disposing DbContext: {e.Message}");
        }

        return calendarEntry;
    }
}