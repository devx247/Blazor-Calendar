using Blazor.Contracts.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Blazor.Infrastructure.Data.TypeConfigurations;

public class LocationTypeConfiguration : IEntityTypeConfiguration<Location>
{
	public void Configure(EntityTypeBuilder<Location> builder)
	{
		builder.Property(e => e.Description).HasMaxLength(255);
		builder.Property(e => e.ChangedAt);
		builder.Property(e => e.Email)
			.HasMaxLength(255)
			.IsUnicode(false);
		builder.Property(e => e.LocationName).HasMaxLength(255);
		builder.Property(e => e.ZipCode)
			.HasMaxLength(255);
		builder.Property(e => e.Street).HasMaxLength(255);
		builder.Property(e => e.PhoneNumber).HasMaxLength(255);
		builder.Property(e => e.Title).HasMaxLength(255);
		builder.Property(e => e.Website).HasMaxLength(255);
	}
}