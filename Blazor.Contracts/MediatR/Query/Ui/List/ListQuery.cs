using Blazor.Contracts.Dto;
using MediatR;

namespace Blazor.Contracts.MediatR.Query.Ui.List;

public sealed record ListQuery(int? VeranstaltungKategorieId) : IRequest<CalendarEntryDto[]>;