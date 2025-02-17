using Blazor.Contracts.MediatR.Query.Ui.List;
using Blazor.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Blazor.Application.MediatR.Query.Ui.List;

public sealed record WarmUpHandler(
	IDbContextFactory<BlazorCalendarDbContext> DbContextFactory,
	ILogger<WarmUpHandler> Logger)
	: IRequestHandler<WarmUpQuery>
{
	public Task Handle(WarmUpQuery request, CancellationToken cancellationToken)
	{
		try
		{
			using var dbContext = DbContextFactory.CreateDbContext();
			_ = dbContext.CalendarEntries.Count();
		}
		catch (Exception e)
		{
			Logger.LogError(e, $"Error disposing DbContext: {e.Message}");
		}

		return Task.CompletedTask;
	}
}