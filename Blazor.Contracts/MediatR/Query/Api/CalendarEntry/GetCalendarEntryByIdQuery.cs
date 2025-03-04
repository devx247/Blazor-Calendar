using Blazor.Contracts.Dto;
using MediatR;

namespace Blazor.Contracts.MediatR.Query.Api.CalendarEntry;

public sealed record GetCalendarEntryByIdQuery(int Id) : IRequest<CalendarEntryDto?>;