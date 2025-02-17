using Blazor.Contracts.Dto;
using Blazor.Contracts.MediatR.Query.Ui.List;
using Blazor.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Blazor.Application.MediatR.Query.Ui.List
{
	public sealed record ListHandler(
		IDbContextFactory<BlazorCalendarDbContext> DbContextFactory,
		ILogger<ListHandler> Logger)
		: IRequestHandler<ListQuery, CalenderEntryDto[]>
	{
		public Task<CalenderEntryDto[]> Handle(ListQuery request, CancellationToken cancellationToken)
		{
			CalenderEntryDto[] veranstaltungen = [];

			try
			{
				using var dbContext = DbContextFactory.CreateDbContext();

				veranstaltungen = dbContext
					.GetCalendarEntries()
					.Select(v => new CalenderEntryDto
					{
						Id = v.Id,
						Title = v.Title,
						Description = v.Description,
						ShortDescription = v.ShortDescription,
						LongDescription = v.LongDescription,
						Photo = v.Photo,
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
			}
			catch (Exception e)
			{
				Logger.LogError(e, $"Error disposing DbContext: {e.Message}");
			}

			return Task.FromResult(veranstaltungen);
		}
	}
}