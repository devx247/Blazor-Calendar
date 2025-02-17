using Blazor.Contracts.Models;
using Microsoft.EntityFrameworkCore;

namespace Blazor.Infrastructure.Data;

public partial class BlazorCalendarDbContext(DbContextOptions<BlazorCalendarDbContext> options)
	: DbContext(options)
{
	public virtual DbSet<Location> Locations { get; set; }

	public virtual DbSet<CalendarEntry> CalendarEntries { get; set; }


	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		modelBuilder.ApplyConfigurationsFromAssembly(typeof(BlazorCalendarDbContext).Assembly);
		
		foreach (var entity in modelBuilder.Model.GetEntityTypes())
		{
			entity.SetTableName(entity.ClrType.Name);
		}

		base.OnModelCreating(modelBuilder);
	}
}