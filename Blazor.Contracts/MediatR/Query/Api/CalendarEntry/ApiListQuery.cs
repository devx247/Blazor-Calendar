using Blazor.Contracts.Dto;
using MediatR;

namespace Blazor.Contracts.MediatR.Query.Api.CalendarEntry;

public sealed record ApiListQuery() : IRequest<CalendarEntryDto[]>;