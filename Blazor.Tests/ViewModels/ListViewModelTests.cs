using Blazor.Application.Common;
using Blazor.Application.ViewModels.CalendarEntry;
using FluentAssertions;

using Xunit.Abstractions;

namespace Blazor.Tests.ViewModels;

public class ListViewModelTests(ITestOutputHelper testOutputHelper)
{
	private readonly ITestOutputHelper _testOutputHelper = testOutputHelper;

	[Fact]
	public void DateSpanWithinDateRange_VonLessThanStartAndBisGreaterThanEnd_ReturnsTrue()
	{
		// Arrange
		var list = new ListViewModel();

		var daterange = new DateRangeRecord
		(
			Start: new DateTimeOffset(2024, 1, 12, 0, 0, 0, DateTimeOffset.Now.Offset),
			End: new DateTimeOffset(2024, 1, 15, 23, 59, 59, DateTimeOffset.Now.Offset)
		);

		var von = new DateTime(2024, 1, 11, 0, 0, 0);
		var bis = new DateTime(2024, 1, 16, 23, 59, 59);

		// Act
		var result = list.DateSpanWithinDateRange(von, bis, daterange);

		// Assert
		result.Should().BeTrue();
	}

	[Fact]
	public void DateSpanWithinDateRange_VonLessThanDateStartAndBisEqualsEnd_ReturnsTrue()
	{
		// Arrange
		var list = new ListViewModel();

		var daterange = new DateRangeRecord
		(
			Start: new DateTimeOffset(2024, 1, 12, 0, 0, 0, DateTimeOffset.Now.Offset),
			End: new DateTimeOffset(2024, 1, 15, 23, 59, 59, DateTimeOffset.Now.Offset)
		);

		var von = new DateTime(2024, 1, 11, 0, 0, 0);
		var bis = new DateTime(2024, 1, 15, 23, 59, 59);

		// Act
		var result = list.DateSpanWithinDateRange(von, bis, daterange);

		// Assert
		result.Should().BeTrue();
	}

	[Fact]
	public void DateSpanWithinDateRange_VonLessEqualsStartAndBisGreaterThanEnd_ReturnsTrue()
	{
		// Arrange
		var list = new ListViewModel();

		var daterange = new DateRangeRecord
		(
			Start: new DateTimeOffset(2024, 1, 12, 0, 0, 0, DateTimeOffset.Now.Offset),
			End:  new DateTimeOffset(2024, 1, 15, 23, 59, 59, DateTimeOffset.Now.Offset)
		);

		var von = new DateTime(2024, 1, 11, 0, 0, 0);
		var bis = new DateTime(2024, 1, 15, 23, 59, 59);

		// Act
		var result = list.DateSpanWithinDateRange(von, bis, daterange);

		// Assert
		result.Should().BeTrue();
	}

	[Fact]
	public void DateSpanWithinDateRange_VonWithinStartAndEndRange_ReturnsTrue()
	{
		// Arrange
		var list = new ListViewModel();

		var daterange = new DateRangeRecord
		(
			Start: new DateTimeOffset(2024, 1, 12, 0, 0, 0, DateTimeOffset.Now.Offset),
			End:  new DateTimeOffset(2024, 1, 15, 23, 59, 59, DateTimeOffset.Now.Offset)
		);

		var von = new DateTime(2024, 1, 13, 0, 0, 0);
		var bis = new DateTime(2024, 1, 17, 23, 59, 59);

		// Act
		var result = list.DateSpanWithinDateRange(von, bis, daterange);

		// Assert
		result.Should().BeTrue();
	}

	[Fact]
	public void DateSpanWithinDateRange_BisWithinStartAndEndRange_ReturnsTrue()
	{
		// Arrange
		var list = new ListViewModel();

		var daterange = new DateRangeRecord
		(
			Start: new DateTimeOffset(2024, 1, 12, 0, 0, 0, DateTimeOffset.Now.Offset),
			End: new DateTimeOffset(2024, 1, 15, 23, 59, 59, DateTimeOffset.Now.Offset)
		);

		var von = new DateTime(2024, 1, 10, 0, 0, 0);
		var bis = new DateTime(2024, 1, 14, 23, 59, 59);

		// Act
		var result = list.DateSpanWithinDateRange(von, bis, daterange);

		// Assert
		result.Should().BeTrue();
	}

	[Fact]
	public void DateSpanWithinDateRange_VonIsNull_ReturnsFalse()
	{
		// Arrange
		var list = new ListViewModel();

		var daterange = new DateRangeRecord
		(
			Start: new DateTimeOffset(2024, 1, 12, 0, 0, 0, DateTimeOffset.Now.Offset),
			End: new DateTimeOffset(2024, 1, 15, 23, 59, 59, DateTimeOffset.Now.Offset)
		);

		DateTime? von = null;
		var bis = new DateTime(2024, 1, 14, 23, 59, 59);

		// Act
		var result = list.DateSpanWithinDateRange(von, bis, daterange);

		// Assert
		result.Should().BeFalse();
	}

	[Fact]
	public void DateSpanWithinDateRange_BisIsNull_ReturnsFalse()
	{
		// Arrange
		var list = new ListViewModel();

		var daterange = new DateRangeRecord
		(
			Start: new DateTimeOffset(2024, 1, 12, 0, 0, 0, DateTimeOffset.Now.Offset),
			End: new DateTimeOffset(2024, 1, 15, 23, 59, 59, DateTimeOffset.Now.Offset)
		);

		var von = new DateTime(2024, 1, 10, 0, 0, 0);
		DateTime? bis = null;

		// Act
		var result = list.DateSpanWithinDateRange(von, bis, daterange);

		// Assert
		result.Should().BeFalse();
	}

	[Fact]
	public void DateWithinDateRange_DateIsNull_ReturnsTrue()
	{
		// Arrange
		var list = new ListViewModel();

		var daterange = new DateRangeRecord
		(
			Start: new DateTimeOffset(2024, 1, 12, 0, 0, 0, DateTimeOffset.Now.Offset),
			End: new DateTimeOffset(2024, 1, 15, 23, 59, 59, DateTimeOffset.Now.Offset)
		);

		DateTime? date = null;

		// Act
		var result = list.DateWithinDateRange(date, daterange);

		// Assert
		result.Should().BeFalse();
	}
}