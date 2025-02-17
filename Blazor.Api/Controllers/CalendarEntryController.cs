using Blazor.Contracts.Dto;
using Blazor.Contracts.MediatR.Query.Api.CalenderEntry;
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

		[HttpGet(Name = nameof(GetAllVeranstaltungen))]
		[Produces("application/json")]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<IActionResult> GetAllVeranstaltungen()
		{
			CalenderEntryDto[] result = await _mediator.Send(new ApiListQuery());

			if (result.Length == 0)
			{
				return NotFound("No calendar entries found");
			}

			return Ok(result);
		}
	}
}