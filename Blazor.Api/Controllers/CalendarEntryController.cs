using Blazor.Contracts.Dto;
using Blazor.Contracts.Events;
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
			CalendarEntryDto[] result = await _mediator.Send(new ApiListQuery());

			if (result.Length == 0)
			{
				return NotFound("No calendar entries found");
			}
			
			return Ok(result);
		}
	}
}