using Blazor.Contracts.Dto;
using Blazor.Contracts.MediatR.Command.Api.CalendarEntry;
using Blazor.Contracts.MediatR.Query.Api.CalendarEntry;
using MassTransit;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Blazor.Api.Controllers
{
	/// <summary>
	/// Api Controller für Veranstaltungen
	/// </summary>
	[Authorize]
	[Route("api/[controller]")]
	[ApiController]
	public class CalendarEntryController : ControllerBase
	{
		private readonly IMediator _mediator;

		/// <summary>
		/// Constructor für VeranstaltungController
		/// </summary>
		/// <param name="mediator"></param>
		public CalendarEntryController(IMediator mediator)
		{
			_mediator = mediator;
		}

		/// <summary>
		/// Get all calendar entries
		/// </summary>
		/// <returns></returns>
		[HttpGet(Name = nameof(GetAllCalendarEntries))]
		[Produces("application/json")]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<IActionResult> GetAllCalendarEntries()
		{
			CalendarEntryDto[] result = await _mediator.Send(new GetAllCalendarEntriesQuery());

			if (result.Length == 0)
			{
				return NotFound("No calendar entries found");
			}
			
			return Ok(result);
		}
		
		/// <summary>
		/// Get a calendar entry by id
		/// </summary>
		/// <param name="id"></param>
		/// <returns></returns>
		[HttpGet("{id:int}", Name = nameof(GetCalendarEntryById))]
		[Produces("application/json")]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<IActionResult> GetCalendarEntryById(int id)
		{
			CalendarEntryDto? result = await _mediator.Send(new GetCalendarEntryByIdQuery(id));

			if (result == null)
			{
				return NotFound("No calendar entry found");
			}
			
			return Ok(result);
		}
		
		/// <summary>
		/// Create a calendar entry
		/// </summary>
		/// <param name="calendarEntryDto"></param>
		/// <returns></returns>
		[HttpPost]
		public async Task<IActionResult> CreateCalendarEntry([FromBody] CalendarEntryDto? calendarEntryDto)
		{
			if (calendarEntryDto == null) return BadRequest($"Invalid calendar entry. Reason: {nameof(calendarEntryDto)} is null");

			var calendarEntry = await _mediator.Send(new CreateCalendarEntryCommand(calendarEntryDto));

			return CreatedAtRoute(nameof(GetCalendarEntryById), new { id = calendarEntry.Id }, calendarEntry);
		}
	}
}