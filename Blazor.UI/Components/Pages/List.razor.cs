using System.Diagnostics;
using System.Text.Json;
using Blazor.Application.Common;
using Blazor.Application.ViewModels.CalendarEntry;
using Blazor.Contracts.Enums;
using Blazor.Contracts.MediatR.Query.Ui.List;
using Blazor.Contracts.Sanitizer;
using Blazor.UI.Components.Base;
using Blazor.UI.Messages;
using BlazorDateRangePicker;
using MediatR;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace Blazor.UI.Components.Pages
{
    public partial class List
    {
        [SupplyParameterFromQuery(Name = "cat")]
        public int? CalendarEntryCategoryId { get; set; }

        [Inject] private IJSRuntime JsRuntime { get; set; } = null!;
        [Inject] private ILogger<List> Logger { get; set; } = null!;
        [Inject] private IHtmlSanitizerAdapter HtmlSanitizer { get; set; } = null!;



        private CardViewModel[] _allCalendarEntries = [];
        private CardViewModel[] _displayedCalendarEntries = [];

        private bool Busy { get; set; } = true;

        private string? _searchTerm;

        public string? SearchTerm
        {
            get => _searchTerm;
            set
            {
                if (_searchTerm == value) return;

                Debug.WriteLine(
                    $"{nameof(List)}.{nameof(SearchTerm)} old val:{_searchTerm} -> new val:{value}");
                _searchTerm = value;
            }
        }

        private void FilterDisplayedItems()
        {
            Debug.WriteLine(
                $"{nameof(List)}.{nameof(FilterDisplayedItems)} invoked. {nameof(SearchTerm)}: {SearchTerm} Range: {_selectedDateRange?.Start} - {_selectedDateRange?.End}");

            var now = DateTime.Now;
            _displayedCalendarEntries = _allCalendarEntries
                .Where(v => _selectedDateRange == null || ViewModel!.DateSpanWithinDateRange(
                    v.From,
                    v.To,
                    new DateRangeRecord(Start: _selectedDateRange.Start, End: _selectedDateRange.End)))
                .Where(v => string.IsNullOrWhiteSpace(SearchTerm) ||
                            v.Description.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase))
                .Select(c =>
                {
                    c.SetReferenceDate(
                        _selectedDateRange == null
                            ? now
                            : new DateTime(DateOnly.FromDateTime(_selectedDateRange.Start.DateTime),
                                TimeOnly.FromDateTime(now)), now);
                    return c;
                })
                .ToArray();


            //ResortDisplayedItems();
        }

        // ResortDisplayedItems can have race-conditions, because it gets called from Filter callback and OnStateChanged callback
        private readonly SemaphoreSlim _resortMutex = new(1, 1);

        private void ResortDisplayedItems()
        {
            try
            {
                _resortMutex.Wait();

                try
                {
                    // Resort based on possible updated OpenState caused by updated ReferenceDateTime (see query above!)
                    _displayedCalendarEntries = _displayedCalendarEntries
                        .OrderBy(v => v.OpenState switch
                        {
                            OpenStateEnum.GreenBlinking => 0,
                            OpenStateEnum.Green => 1,
                            OpenStateEnum.Orange => 2,
                            OpenStateEnum.Red => 3,
                            OpenStateEnum.None => 4,
                            _ => 4
                        })
                        .ThenBy(v => v.From)
                        .ThenBy(v =>
                            v.GetHashCode()) // Ensure consistent order on items with same OpenState and same From datetime
                        .ToArray();
                }
                finally
                {
                    _resortMutex.Release();
                }
            }
            catch (Exception e)
            {
                Logger.LogError(e, e.Message);
            }
        }

        protected override async Task OnInitializedAsync()
        {
            try
            {
                Logger.LogInformation($"App Version: {App.Version}");

                
                Stopwatch sw = new Stopwatch();
                sw.Start();

                //_ = _dbContext.OpeningEvent.Take(1); // warm up query

                await Mediator.Send(new WarmUpQuery());

                sw.Stop();
                Logger.LogInformation(
                    $"{nameof(List)}.{nameof(OnInitialized)} db load time: {sw.ElapsedMilliseconds} msec.");
            }
            catch (Exception e)
            {
                Logger.LogError(e, e.Message);
            }
        }

        [Inject] private IMediator Mediator { get; set; } = null!;

        private async Task FetchVeranstaltungen()
        {
            Stopwatch sw = new Stopwatch();
            sw.Start();

            var veranstaltungDtos = await Mediator.Send(new ListQuery(CalendarEntryCategoryId));

            _allCalendarEntries = veranstaltungDtos
                .Select(v => new CardViewModel(v, HtmlSanitizer) { IsBusy = true })
                .ToArray();

            sw.Stop();
            Logger.LogInformation(
                $"{nameof(List)}.{nameof(FetchVeranstaltungen)} db load time: {sw.ElapsedMilliseconds} msec. {nameof(CalendarEntryCategoryId)}:{CalendarEntryCategoryId} {nameof(_selectedDateRange)}.Start-End: {_selectedDateRange?.Start}-{_selectedDateRange?.End}");
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            try
            {
                IJSObjectReference? jsModule =
                    await JsRuntime.InvokeAsync<IJSObjectReference?>("import",
                        "./Components/Pages/List.razor.js");

                if (jsModule != null)
                {
                    var result = await jsModule.InvokeAsync<string>("postBoundsRectFromListView");
                    Debug.WriteLine("postBoundsRectFromListView - SUCCESS.");

                    if (!string.IsNullOrWhiteSpace(result))
                    {
                        var message = JsonSerializer.Deserialize<PostMessageListView>(result);
                        Logger.LogInformation(
                            $"{nameof(List)}.{nameof(OnAfterRenderAsync)} IFRAME Content sent updated metrics: width/height:{message?.Width}/{message?.Height}");
                    }
                    else
                    {
                        Logger.LogInformation(
                            $"{nameof(List)}.{nameof(OnAfterRenderAsync)} IFRAME Content sent updated metrics but returned result is null");
                    }
                }
                else
                {
                    Debug.WriteLine("postBoundsRectFromListView - FAILED: jsModule is null");
                }
            }
            catch (Exception e)
            {
                Logger.LogError(e, e.Message);
            }
        }

        
        private DateRange? _selectedDateRange;

        private async Task OnDateRangeSelected(DateRange dateRange)
        {
            try
            {
                Busy = true;
                _selectedDateRange = dateRange;
                Logger.LogInformation(
                    $"{nameof(List)}.{nameof(OnDateRangeSelected)} range: {dateRange.Start} - {dateRange.End}");

                await FetchVeranstaltungen();
                FilterDisplayedItems();
            }
            catch (Exception e)
            {
                Logger.LogError(e, e.Message);
            }
            finally
            {
                Busy = false;
            }
        }


        private void CardStateChanged(StateChangedEventArgs<CardViewModel> stateChangedEventArgs)
        {
            Logger.LogInformation($"{nameof(CardStateChanged)} invoked for viewmodel of " +
                                  $"entry:{stateChangedEventArgs.ViewModel?.CalendarEntryId}/{stateChangedEventArgs.ViewModel?.Description} " +
                                  $"with changed property: {stateChangedEventArgs.PropertyChangedEventArgs?.PropertyName} " +
                                  $"oldval:{stateChangedEventArgs.PropertyChangedEventArgs?.OldValue}, " +
                                  $"newval: {stateChangedEventArgs.PropertyChangedEventArgs?.NewValue}");

            //ResortDisplayedItems();
        }
    }
}