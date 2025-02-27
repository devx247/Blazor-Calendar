using Microsoft.AspNetCore.Components;

namespace Blazor.UI.Components.Pages;

public partial class Detail
{
    [Parameter]
    public int CalendarEntryId { get; set; }
    
    [Parameter]
    [SupplyParameterFromQuery(Name = nameof(LongDescription))]
    public string? LongDescription { get; set; }
}