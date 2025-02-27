using Blazor.Contracts.ViewModels.Base;

namespace Blazor.UI.Components.Base;

public record StateChangedEventArgs<TViewModel>(
    TViewModel? ViewModel,
    PropertyChangedEventArgsEx? PropertyChangedEventArgs)
    where TViewModel : BaseViewModel;