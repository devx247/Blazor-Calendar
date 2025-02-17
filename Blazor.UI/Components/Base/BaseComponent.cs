using System.ComponentModel;
using Blazor.Contracts;
using Blazor.Contracts.ViewModels.Base;
using Microsoft.AspNetCore.Components;

namespace Blazor.UI.Components.Base;

public abstract class BaseComponent : ComponentBase, IDisposable, IAsyncDisposable
{
	public void Dispose()
	{
		DisposeCore(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void DisposeCore(bool disposing)
	{
		if (disposing)
		{
			// Release any managed resources
		}

		// Release unmanaged resources
	}

	protected virtual ValueTask DisposeAsyncCore()
	{
		return ValueTask.CompletedTask;
	}

	public async ValueTask DisposeAsync()
	{
		await DisposeAsyncCore().ConfigureAwait(continueOnCapturedContext: false);

		DisposeCore(disposing: false);
		GC.SuppressFinalize(this);
	}
}

public abstract class MvvmComponentBase<TViewModel> : BaseComponent
	where TViewModel : BaseViewModel
{
	[Parameter] public TViewModel? ViewModel { get; set; }

	[Parameter] public bool? SelfRenderOnStateChanged { get; set; }

	[Parameter] public EventCallback<StateChangedEventArgs<TViewModel>> OnStateChanged { get; set; }


	protected override async Task OnParametersSetAsync()
	{
		await base.OnParametersSetAsync();

		SelfRenderOnStateChanged ??= true;
		
		if (ViewModel == null)
		{
			var viewModel = IoC.Services.GetService<TViewModel>();
			ViewModel = viewModel ?? Activator.CreateInstance<TViewModel>();
		}

		ViewModel.PropertyChanged -= ViewModelOnPropertyChanged;
		ViewModel.PropertyChanged += ViewModelOnPropertyChanged;
	}


	private async void ViewModelOnPropertyChanged(object? sender, PropertyChangedEventArgs e)
	{
		if (SelfRenderOnStateChanged.HasValue && SelfRenderOnStateChanged.Value)
		{
			await InvokeAsync(StateHasChanged);
		}

		var args = e as PropertyChangedEventArgs2;

		await InvokeAsync(() => OnStateChanged.InvokeAsync(new StateChangedEventArgs<TViewModel>(ViewModel, args)));
	}

	protected override async ValueTask DisposeAsyncCore()
	{
		if (ViewModel == null) return;

		ViewModel.PropertyChanged -= ViewModelOnPropertyChanged;
		await ViewModel.DisposeAsync();
	}
}

public record StateChangedEventArgs<TViewModel>(
	TViewModel? ViewModel,
	PropertyChangedEventArgs2? PropertyChangedEventArgs)
	where TViewModel : BaseViewModel;