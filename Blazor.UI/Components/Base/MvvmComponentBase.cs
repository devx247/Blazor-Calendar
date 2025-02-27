using System.ComponentModel;
using Blazor.Contracts;
using Blazor.Contracts.ViewModels.Base;
using Microsoft.AspNetCore.Components;

namespace Blazor.UI.Components.Base;

public abstract class MvvmComponentBase<TViewModel> : BaseComponent
    where TViewModel : BaseViewModel
{
    private ILogger<TViewModel>? _logger;


    [Parameter] public TViewModel? ViewModel { get; set; }

    [Parameter] public bool? SelfRenderOnStateChanged { get; set; }

    [Parameter] public EventCallback<StateChangedEventArgs<TViewModel>> OnStateChanged { get; set; }


    protected override void OnInitialized()
    {
        base.OnInitialized();

        _logger = IoC.Services.GetService<ILogger<TViewModel>>();
    }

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
        try
        {
            if (SelfRenderOnStateChanged.HasValue && SelfRenderOnStateChanged.Value)
            {
                await InvokeAsync(StateHasChanged);
            }

            var args = e as PropertyChangedEventArgsEx;

            await InvokeAsync(() => OnStateChanged.InvokeAsync(new StateChangedEventArgs<TViewModel>(ViewModel, args)));
        }
        catch (Exception exception)
        {
            _logger?.LogError(exception, "Error in {MvvmComponent} {ViewModelName}",
                nameof(MvvmComponentBase<TViewModel>), typeof(TViewModel).Name);
        }
    }

    protected override async ValueTask DisposeAsyncCore()
    {
        if (ViewModel == null) return;

        ViewModel.PropertyChanged -= ViewModelOnPropertyChanged;
        await ViewModel.DisposeAsync();
    }
}