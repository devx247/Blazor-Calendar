using Blazor.Contracts.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Blazor.Infrastructure.Data.TypeConfigurations;

public class CalendarEntryTypeConfiguration : IEntityTypeConfiguration<CalendarEntry>
{
	public void Configure(EntityTypeBuilder<CalendarEntry> builder)
	{
		builder.Property(e => e.Description).HasMaxLength(255);
		builder.Property(e => e.ChangedAt);
		builder.Property(e => e.PhotoTitle).IsUnicode(false);
		builder.Property(e => e.ShortDescription).HasMaxLength(255);
		builder.Property(e => e.LocationId).IsRequired(false);
		builder.Property(e => e.Title).HasMaxLength(255);

		builder.HasOne(d => d.Location)
			.WithMany(p => p.OpeningEvents)
			.HasForeignKey(d => d.LocationId)
			.OnDelete(DeleteBehavior.ClientSetNull);
	}
}