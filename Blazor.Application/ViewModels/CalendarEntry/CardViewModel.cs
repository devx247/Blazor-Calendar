using Blazor.Contracts;
using Blazor.Contracts.Dto;
using Blazor.Contracts.Enums;
using Blazor.Contracts.Sanitizer;
using Blazor.Contracts.Services;
using Blazor.Contracts.ViewModels.Base;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Blazor.Application.ViewModels.CalendarEntry;

public sealed class CardViewModel : BaseViewModel
{
    private readonly byte[]? _rawFoto;
    private string? _renderedTitleFoto;

    private ILogger<CardViewModel>? Logger { get; }
    private DateTime _referenceDateTime;

    private DateTime ReferenceDateTime
    {
        get => _referenceDateTime;
        set => SetProperty(ref _referenceDateTime, value);
    }

    private DateTime Now { get; set; }
    private bool IsReferenceDateTimeWithinOpenTime => From <= ReferenceDateTime && To >= ReferenceDateTime;
    private bool IsNowWithinOpenTime => From <= Now && To >= Now;

#pragma warning disable CS8524 // default switch arm is not required. all enum values are handled.
#pragma warning restore CS8524
    private OpenStateEnum _openState;

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.
    public CardViewModel()
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.
    {
        // IoC needs some default .ctor 
    }

    public CardViewModel(CalendarEntryDto calendarEntry,
        IHtmlSanitizerAdapter? htmlSanitizer = null,
        IHolidayService? holidayService = null,
        ILogger<CardViewModel>? logger = null)
    {
        var htmlSanitizer1 = htmlSanitizer ?? IoC.Services.GetRequiredService<IHtmlSanitizerAdapter>();
        holidayService ??= IoC.Services.GetRequiredService<IHolidayService>();
        Logger = logger ?? IoC.Services.GetService<ILogger<CardViewModel>>();


        holidayService.GetAustrianHolidays();

        Title = calendarEntry.Title ?? string.Empty;
        Description = calendarEntry.Description ?? string.Empty;

        From = calendarEntry.From;

        if (calendarEntry.To.HasValue)
        {
            var bis = calendarEntry.To.Value;
            To = new DateTime(bis.Year, bis.Month, bis.Day, 23, 59, 59);
        }


        Street = calendarEntry.Location.Street ?? string.Empty;
        ZipCode = calendarEntry.Location.ZipCode ?? string.Empty;
        Location = calendarEntry.Location.LocationName ?? string.Empty;

        CalendarEntryId = calendarEntry.Id;
        _rawFoto = calendarEntry.Photo;
        PhotoTitle = calendarEntry.PhotoTitle ?? string.Empty;

        ShortDescription = calendarEntry.ShortDescription ?? string.Empty;


        LongDescription = calendarEntry.LongDescription ?? string.Empty;

        #region HTML Sanitize

        Title = htmlSanitizer1.Sanitize(Title);
        Description = htmlSanitizer1.Sanitize(Description);

        Street = htmlSanitizer1.Sanitize(Street);
        ZipCode = htmlSanitizer1.Sanitize(ZipCode);
        Location = htmlSanitizer1.Sanitize(Location);

        PhotoTitle = htmlSanitizer1.Sanitize(PhotoTitle);

        ShortDescription = htmlSanitizer1.Sanitize(ShortDescription);
        LongDescription = htmlSanitizer1.Sanitize(LongDescription);

        #endregion
    }


    public string PhotoTitle { get; set; } = string.Empty;
    public bool IsOpen => IsReferenceDateTimeWithinOpenTime || IsNowWithinOpenTime;
    public string ShortDescription { get; set; }
    public string Title { get; init; }
    public string Description { get; init; }
    public DateTime? From { get; init; }
    public DateTime? To { get; init; }
    public string Street { get; init; }
    public string ZipCode { get; init; }
    public string Location { get; init; }
    public string LongDescription { get; }

    public string TitlePhoto => _rawFoto == null || _rawFoto.Length == 0
        ? string.Empty
        : _renderedTitleFoto ??= $"data:image;base64,{Convert.ToBase64String(_rawFoto)}";

    public int CalendarEntryId { get; init; }

    public OpenStateEnum OpenState
    {
        get => _openState;
        set => SetProperty(ref _openState, value);
    }

    public void SetReferenceDate(DateTime? refDateTime, DateTime? now)
    {
        ArgumentNullException.ThrowIfNull(refDateTime, nameof(refDateTime));
        ArgumentNullException.ThrowIfNull(now, nameof(now));

        ReferenceDateTime = refDateTime.Value;
        Now = now.Value;

        UpdateOpenState();
    }

    private void UpdateOpenState()
    {
        OpenState = OpenStateEnum.GreenBlinking;
        Logger?.LogInformation(
            $"{nameof(OpenState)}:{OpenState} {nameof(CalendarEntryId)}:{CalendarEntryId} {nameof(Description)}:{Description}" +
            $" {nameof(From)}-{nameof(To)}:{(From.HasValue ? From.Value : "NULL")}-{(To.HasValue ? To.Value : "NULL")} {nameof(ReferenceDateTime)}:{ReferenceDateTime} {nameof(Now)}:{Now}" +
            $" {nameof(IsOpen)}:{IsOpen} [{nameof(IsReferenceDateTimeWithinOpenTime)}:{IsReferenceDateTimeWithinOpenTime}, {nameof(IsNowWithinOpenTime)}:{IsNowWithinOpenTime}],");
    }

    public void TestPropertyChange()
    {
        OpenState = GetNextOpenState(OpenState);
        Logger?.LogInformation($"{nameof(TestPropertyChange)} - Viewmodel with {nameof(CalendarEntryId)}:{CalendarEntryId} set {nameof(OpenState)}:{OpenState}");
    }

    private static OpenStateEnum GetNextOpenState(OpenStateEnum openState) => openState switch
    {
        OpenStateEnum.Red => OpenStateEnum.Orange,
        OpenStateEnum.Orange => OpenStateEnum.Green,
        OpenStateEnum.Green => OpenStateEnum.GreenBlinking,
        OpenStateEnum.GreenBlinking => OpenStateEnum.None,
        _ => OpenStateEnum.Red
    };
}