using Blazor.Contracts.Dto;
using Blazor.Contracts.Events;
using Blazor.Contracts.MediatR.Query.Api.CalenderEntry;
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
		private readonly IPublishEndpoint _publishEndpoint;

		/// <summary>
		/// Constructor für VeranstaltungController
		/// </summary>
		/// <param name="mediator"></param>
		/// <param name="publishEndpoint"></param>
		public CalendarEntryController(IMediator mediator, IPublishEndpoint publishEndpoint)
		{
			_mediator = mediator;
			_publishEndpoint = publishEndpoint;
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
			CalenderEntryDto[] result = await _mediator.Send(new ApiListQuery());

			if (result.Length == 0)
			{
				return NotFound("No calendar entries found");
			}

			var catalogEntryIds = result.Select(v => v.Id).ToArray();
			var catalogEntryGetEvent = new CatalogEntryGetEvent(catalogEntryIds);
			
			await _publishEndpoint.Publish(catalogEntryGetEvent);
			
			return Ok(result);
		}
	}
}