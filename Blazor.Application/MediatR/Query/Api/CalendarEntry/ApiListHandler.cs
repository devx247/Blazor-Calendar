using Blazor.Application.MediatR.Query.Ui.List;
using Blazor.Contracts.Dto;
using Blazor.Contracts.Events;
using Blazor.Contracts.MediatR.Query.Api.CalendarEntry;
using Blazor.Infrastructure.Data;
using MassTransit;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Blazor.Application.MediatR.Query.Api.CalendarEntry
{
	public sealed record ApiListHandler(
		IDbContextFactory<BlazorCalendarDbContext> DbContextFactory,
		ILogger<ListHandler> Logger,
		IPublishEndpoint PublishEndpoint)
		: IRequestHandler<ApiListQuery, CalendarEntryDto[]>
	{
		public async Task<CalendarEntryDto[]> Handle(ApiListQuery request, CancellationToken cancellationToken)
		{
			CalendarEntryDto[] calendarEntryDtos = [];

			try
			{
				await using var dbContext = await DbContextFactory.CreateDbContextAsync(cancellationToken);

				calendarEntryDtos = dbContext
					.GetCalendarEntries()
					.Select(v => new CalendarEntryDto
					{
						Id = v.Id,
						Title = v.Title,
						Description = v.Description,
						ShortDescription = v.ShortDescription,
						LongDescription = v.LongDescription,
						PhotoTitle = v.PhotoTitle,
						From = v.From,
						To = v.To,
						Location = new LocationDto
						{
							LocationName = v.Location.LocationName,
							ZipCode = v.Location.ZipCode,
							Street = v.Location.Street,
						}
					}).ToArray();
				
				var catalogEntryIds = calendarEntryDtos.Select(v => v.Id).ToArray();
				var catalogEntryGetEvent = new CatalogEntryGetEvent(catalogEntryIds);
			
				await PublishEndpoint.Publish(catalogEntryGetEvent, cancellationToken);
			}
			catch (Exception e)
			{
				Logger.LogError(e, $"Error disposing DbContext: {e.Message}");
			}

			return calendarEntryDtos;
		}
	}
}