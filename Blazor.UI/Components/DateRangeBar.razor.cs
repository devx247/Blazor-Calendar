using Blazor.UI.State;
using BlazorDateRangePicker;
using Microsoft.AspNetCore.Components;

namespace Blazor.UI.Components;

public partial class DateRangeBar
{
	DateTimeOffset? StartDate { get; set; }
	DateTimeOffset? EndDate { get; set; }

	[Parameter] public EventCallback<DateRange> OnDateRangeSelect { get; set; }

	[Inject] private ILogger<DateRangeBar> Logger { get; set; } = null!;
	[Inject] private StateContainer StateContainer { get; set; } = null!;

	protected override void OnInitialized()
	{
		StartDate = StateContainer.StartDate ?? DateTime.Today;
		EndDate = StateContainer.EndDate ?? new DateTimeOffset(
			DateOnly.FromDateTime(DateTime.Today.AddDays(1)),
			new TimeOnly(23, 59, 59), DateTimeOffset.Now.Offset);
	}

	private void OnRangeSelect(DateRange dateRange)
	{
		StateContainer.StartDate = dateRange.Start;
		StateContainer.EndDate = dateRange.End;

		OnDateRangeSelect.InvokeAsync(dateRange);
	}


	DateRangePicker? _picker;
	
	protected override async Task OnAfterRenderAsync(bool firstRender)
	{
		if (firstRender)
		{
			if (_picker == null)
			{
				Logger.LogError($"{nameof(_picker)} is null");
				return;
			}

			await _picker.OnRangeSelect.InvokeAsync(_picker is { TStartDate: not null, TEndDate: not null }
				? new DateRange()
				{
					Start = _picker.TStartDate.Value,
					End = _picker.TEndDate.Value
				}
				: new DateRange());
		}
	}

	private void TodayClick(DateRangePicker picker)
	{
		var today = DateTime.Today;
		var start = new DateTimeOffset(DateOnly.FromDateTime(today), new TimeOnly(0, 0, 0), DateTimeOffset.Now.Offset);
		var end = new DateTimeOffset(DateOnly.FromDateTime(today), new TimeOnly(23, 59, 59), DateTimeOffset.Now.Offset);

		StartDate = start;
		EndDate = end;

		picker.Close();
		picker.OnRangeSelect.InvokeAsync(new DateRange() { Start = StartDate.Value, End = EndDate.Value });
	}
}