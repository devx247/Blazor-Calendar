using System.Web;
using Blazor.Contracts.Enums;

namespace Blazor.UI.Components;

public partial class Card
{
	private string DetailUrl =>
		$"/detail/{ViewModel?.CalendarEntryId}?{nameof(ViewModel.LongDescription)}={HttpUtility.UrlEncode(ViewModel?.LongDescription)}";

	private string OpenState => ViewModel == null
		? "none"
		: ViewModel.OpenState switch
		{
			OpenStateEnum.GreenBlinking => "green-blinking",
			OpenStateEnum.Green => "green",
			OpenStateEnum.Orange => "orange",
			OpenStateEnum.Red => "red",
			_ => "none"
		};


	private string Day => ViewModel is not { From: not null }
		? "--"
		: ViewModel.From.Value.DayOfWeek switch
		{
			DayOfWeek.Monday => "MO",
			DayOfWeek.Tuesday => "DI",
			DayOfWeek.Wednesday => "MI",
			DayOfWeek.Thursday => "DO",
			DayOfWeek.Friday => "FR",
			DayOfWeek.Saturday => "SA",
			DayOfWeek.Sunday => "SO",
			_ => throw new ArgumentOutOfRangeException()
		};

	private string Date => ViewModel is not { From: not null } ? "-" : ViewModel.From.Value.Day.ToString();

	protected override async Task OnParametersSetAsync()
	{
		await base.OnParametersSetAsync();

		if (ViewModel == null) return;
		ViewModel.IsBusy = false;
	}

	protected override async ValueTask DisposeAsyncCore()
	{
		if (ViewModel == null) return;
		await ViewModel.DisposeAsync();
	}

	private void OnTestPropertyChange()
	{
		ViewModel?.TestPropertyChange();
	}
}