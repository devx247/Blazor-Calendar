using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace Blazor.UI.Components;

public partial class SearchBar
{
    [Parameter] public string? SearchTerm { get; set; }


    [Parameter] public EventCallback<string?> SearchTermChanged { get; set; }

    private async Task OnSearchClick()
    {
        System.Diagnostics.Debug.WriteLine($"{nameof(SearchBar)}.{nameof(OnSearchClick)} - invoked with {nameof(SearchTerm)}:{SearchTerm}");

        await SearchTermChanged.InvokeAsync(SearchTerm);
    }

    private const string EnterKey = "Enter";

    private async Task OnKeyDown(KeyboardEventArgs keyboardEventArgs)
    {
        System.Diagnostics.Debug.WriteLine($"{nameof(SearchBar)}.{nameof(OnKeyDown)} invoked with key: {keyboardEventArgs.Key} / code: {keyboardEventArgs.Code}");

        if (!keyboardEventArgs.Key.Equals(EnterKey, StringComparison.OrdinalIgnoreCase)) return;

        await OnSearchClick();
    }
}