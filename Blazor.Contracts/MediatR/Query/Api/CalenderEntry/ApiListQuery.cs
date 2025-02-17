using Blazor.Contracts.Dto;
using MediatR;

namespace Blazor.Contracts.MediatR.Query.Api.CalenderEntry;

public sealed record ApiListQuery() : IRequest<CalenderEntryDto[]>;