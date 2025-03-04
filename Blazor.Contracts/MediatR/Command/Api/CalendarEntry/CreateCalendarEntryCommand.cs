using Blazor.Contracts.Dto;
using MediatR;

namespace Blazor.Contracts.MediatR.Command.Api.CalendarEntry;

public record CreateCalendarEntryCommand(CalendarEntryDto CalendarEntryDto) : IRequest<Models.CalendarEntry>;
